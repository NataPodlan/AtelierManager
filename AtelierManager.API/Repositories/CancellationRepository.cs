using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;

namespace AtelierManager.API.Repositories;

public class CancellationRepository
{
    private readonly DatabaseConnection _database;

    public CancellationRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Получение списка запросов на отмену заказов
    public async Task<List<CancellationListDto>> GetAllAsync(string? status)
    {
        var cancellations = new List<CancellationListDto>();

        const string sql = """
        SELECT r.request_id, r.order_id, r.request_date,
               c.client_id, c.full_name, r.reason,
               r.approved_refund_amount, s.status_name
        FROM sales.cancellation_request r
        JOIN sales.customer_order o ON o.order_id = r.order_id
        JOIN sales.application a ON a.application_id = o.application_id
        JOIN sales.client c ON c.client_id = a.client_id
        JOIN sales.vw_cancellation_current_status s ON s.request_id = r.request_id
        WHERE (@status IS NULL OR s.status_name = @status)
        ORDER BY r.request_date DESC, r.request_id DESC;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметра фильтрации
        command.Parameters.Add("@status", SqlDbType.NVarChar, 30).Value = (object?)status ?? DBNull.Value;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            cancellations.Add(new CancellationListDto
            {
                RequestId = reader.GetInt32(0),
                OrderId = reader.GetInt32(1),
                RequestDate = reader.GetDateTime(2),
                ClientId = reader.GetInt32(3),
                ClientName = reader.GetString(4),
                Reason = reader.GetString(5),
                ApprovedRefundAmount = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                Status = reader.GetString(7)
            });
        }

        return cancellations;
    }

    // Получение подробных сведений о запросе на отмену заказа
    public async Task<CancellationDto?> GetByOrderAsync(int orderId)
    {
        const string sql = """
        SELECT r.request_id, r.order_id, r.request_date,
               r.reason, r.approved_refund_amount,
               s.status_name, m.employee_id, m.full_name
        FROM sales.cancellation_request r
        JOIN sales.vw_cancellation_current_status s ON s.request_id = r.request_id
        JOIN sales.vw_order_manager m ON m.order_id = r.order_id
        WHERE r.order_id = @order_id;

        SELECT h.history_id, h.status_id, s.status_name,
               h.change_date, h.comment, h.employee_id, e.full_name
        FROM sales.cancellation_status_history h
        JOIN sales.cancellation_request r ON r.request_id = h.request_id
        JOIN dbo.cancellation_status s ON s.status_id = h.status_id
        LEFT JOIN hr.employee e ON e.employee_id = h.employee_id
        WHERE r.order_id = @order_id
        ORDER BY h.change_date, h.history_id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заказа
        command.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;

        // Получение сведений о запросе
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        var cancellation = new CancellationDto
        {
            RequestId = reader.GetInt32(0),
            OrderId = reader.GetInt32(1),
            RequestDate = reader.GetDateTime(2),
            Reason = reader.GetString(3),
            ApprovedRefundAmount = reader.IsDBNull(4) ? null : reader.GetDecimal(4),
            Status = reader.GetString(5),
            ManagerId = reader.GetInt32(6),
            ManagerName = reader.GetString(7)
        };

        // Переход к результату второго SQL-запроса
        await reader.NextResultAsync();

        // Получение истории изменения статусов запроса
        while (await reader.ReadAsync())
        {
            cancellation.History.Add(new StatusHistoryDto
            {
                HistoryId = reader.GetInt32(0),
                StatusId = reader.GetInt32(1),
                StatusName = reader.GetString(2),
                ChangeDate = reader.GetDateTime(3),
                Comment = reader.IsDBNull(4) ? null : reader.GetString(4),
                EmployeeId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                EmployeeName = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }

        return cancellation;
    }

    // Одобрение запроса на отмену заказа
    public async Task ApproveAsync(int id, decimal refundAmount, string? paymentMethod, string? comment)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @order_id int,
                    @paid_amount decimal(18,2),
                    @employee_id int,
                    @order_status nvarchar(30),
                    @request_status nvarchar(30),
                    @payment_id int;

            -- Получение сведений о запросе и заказе

            SELECT @order_id = r.order_id,
                   @paid_amount = c.paid_amount,
                   @employee_id = c.employee_id,
                   @order_status = c.status_name,
                   @request_status = s.status_name
            FROM sales.cancellation_request r
            JOIN sales.vw_order_context c ON c.order_id = r.order_id
            LEFT JOIN sales.vw_cancellation_current_status s ON s.request_id = r.request_id
            WHERE r.request_id = @id;

            -- Проверки

            IF @order_id IS NULL
                THROW 50801, N'Запрос на отмену не найден', 1;

            IF @request_status IS NULL OR @request_status <> N'На рассмотрении'
                THROW 50804, N'Запрос уже рассмотрен', 1;

            IF @order_status IS NULL OR @order_status NOT IN (N'Ожидает предоплаты', N'В производстве')
                THROW 50805, N'Отмена заказа в текущем статусе запрещена', 1;

            IF @refund_amount > @paid_amount
                THROW 50806, N'Сумма возврата превышает оплаченную сумму', 1;

            -- Сохранение согласованной суммы возврата

            UPDATE sales.cancellation_request
            SET approved_refund_amount = @refund_amount
            WHERE request_id = @id;

            -- Одобрение запроса

            INSERT INTO sales.cancellation_status_history
                (request_id, status_id, employee_id, comment)
            VALUES
                (@id, (SELECT status_id FROM dbo.cancellation_status WHERE status_name = N'Одобрен'),
                 @employee_id, @comment);

            -- Регистрация возврата денежных средств

            IF @refund_amount > 0
            BEGIN
                INSERT INTO sales.payment
                    (order_id, request_id, amount, payment_method, payment_type)
                VALUES
                    (@order_id, @id, @refund_amount, @payment_method, N'Возврат средств');

                SET @payment_id = CAST(SCOPE_IDENTITY() AS int);

                INSERT INTO sales.payment_status_history
                    (payment_id, status_id, employee_id, comment)
                VALUES
                    (@payment_id, (SELECT status_id FROM dbo.payment_status WHERE status_name = N'Проведен'),
                     @employee_id, N'Возврат средств при отмене заказа');
            END;

            -- Отмена заказа

            INSERT INTO sales.order_status_history
                (order_id, status_id, employee_id, comment)
            VALUES
                (@order_id, (SELECT status_id FROM dbo.order_status WHERE status_name = N'Отменен'),
                 @employee_id, N'Заказ отменен по запросу клиента');

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;

            THROW;
        END CATCH;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@payment_method", SqlDbType.NVarChar, 50).Value = (object?)paymentMethod ?? DBNull.Value;
        command.Parameters.Add("@comment", SqlDbType.NVarChar, 300).Value = (object?)comment ?? DBNull.Value;

        // Передача суммы возврата с указанием точности
        var refundParameter = command.Parameters.Add("@refund_amount", SqlDbType.Decimal);
        refundParameter.Precision = 10;
        refundParameter.Scale = 2;
        refundParameter.Value = refundAmount;

        // Выполнение операции одобрения запроса
        await command.ExecuteNonQueryAsync();
    }

    // Отклонение запроса на отмену заказа
    public async Task RejectAsync(int id, string comment)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @order_id int,
                    @employee_id int,
                    @status nvarchar(30);

            -- Получение сведений о запросе

            SELECT @order_id = r.order_id,
                   @employee_id = m.employee_id,
                   @status = s.status_name
            FROM sales.cancellation_request r
            LEFT JOIN sales.vw_order_manager m ON m.order_id = r.order_id
            LEFT JOIN sales.vw_cancellation_current_status s ON s.request_id = r.request_id
            WHERE r.request_id = @id;

            -- Проверки

            IF @order_id IS NULL
                THROW 50901, N'Запрос на отмену не найден', 1;

            IF @status IS NULL OR @status <> N'На рассмотрении'
                THROW 50904, N'Запрос уже рассмотрен', 1;

            -- Отклонение запроса

            INSERT INTO sales.cancellation_status_history
                (request_id, status_id, employee_id, comment)
            VALUES
                (@id, (SELECT status_id FROM dbo.cancellation_status WHERE status_name = N'Отклонен'),
                 @employee_id, @comment);

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;

            THROW;
        END CATCH;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@comment", SqlDbType.NVarChar, 300).Value = comment;

        // Выполнение операции отклонения запроса
        await command.ExecuteNonQueryAsync();
    }
}