using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;

namespace AtelierManager.API.Repositories;

public class OrderRepository
{
    private readonly DatabaseConnection _database;

    public OrderRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Получение списка заказов
    public async Task<List<OrderListDto>> GetAllAsync(string? search, int? statusId, int? clientId, DateTime? dateFrom, DateTime? dateTo)
    {
        var orders = new List<OrderListDto>();

        const string sql = """
        SELECT o.order_id, o.application_id, a.client_id,
               c.full_name, o.order_date, o.total_cost,
               o.planned_ready_date, s.status_name
        FROM sales.customer_order o
        JOIN sales.application a ON a.application_id = o.application_id
        JOIN sales.client c ON c.client_id = a.client_id
        JOIN sales.vw_order_current_status s ON s.order_id = o.order_id
        WHERE (@search IS NULL OR c.full_name LIKE N'%' + @search + N'%')
          AND (@status_id IS NULL OR s.status_id = @status_id)
          AND (@client_id IS NULL OR a.client_id = @client_id)
          AND (@date_from IS NULL OR CAST(o.order_date AS date) >= @date_from)
          AND (@date_to IS NULL OR CAST(o.order_date AS date) <= @date_to)
        ORDER BY o.order_date DESC, o.order_id DESC;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров поиска и фильтрации
        command.Parameters.Add("@search", SqlDbType.NVarChar, 150).Value = (object?)search ?? DBNull.Value;
        command.Parameters.Add("@status_id", SqlDbType.Int).Value = (object?)statusId ?? DBNull.Value;
        command.Parameters.Add("@client_id", SqlDbType.Int).Value = (object?)clientId ?? DBNull.Value;
        command.Parameters.Add("@date_from", SqlDbType.Date).Value = (object?)dateFrom ?? DBNull.Value;
        command.Parameters.Add("@date_to", SqlDbType.Date).Value = (object?)dateTo ?? DBNull.Value;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            orders.Add(new OrderListDto
            {
                OrderId = reader.GetInt32(0),
                ApplicationId = reader.GetInt32(1),
                ClientId = reader.GetInt32(2),
                ClientName = reader.GetString(3),
                OrderDate = reader.GetDateTime(4),
                TotalCost = reader.GetDecimal(5),
                PlannedReadyDate = reader.GetDateTime(6),
                Status = reader.GetString(7)
            });
        }

        return orders;
    }

    // Получение подробных сведений о заказе
    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        const string sql = """
        SELECT o.order_id, o.application_id, a.client_id,
               c.full_name, o.order_date, o.characteristics,
               o.material, o.color, o.individual_measurements,
               o.sewing_features, o.total_cost, o.planned_ready_date,
               s.status_name, m.employee_id, m.full_name
        FROM sales.customer_order o
        JOIN sales.application a ON a.application_id = o.application_id
        JOIN sales.client c ON c.client_id = a.client_id
        JOIN sales.vw_order_current_status s ON s.order_id = o.order_id
        JOIN sales.vw_order_manager m ON m.order_id = o.order_id
        WHERE o.order_id = @id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заказа
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new OrderDto
        {
            OrderId = reader.GetInt32(0),
            ApplicationId = reader.GetInt32(1),
            ClientId = reader.GetInt32(2),
            ClientName = reader.GetString(3),
            OrderDate = reader.GetDateTime(4),
            Characteristics = reader.GetString(5),
            Material = reader.GetString(6),
            Color = reader.GetString(7),
            IndividualMeasurements = reader.GetString(8),
            SewingFeatures = reader.IsDBNull(9) ? null : reader.GetString(9),
            TotalCost = reader.GetDecimal(10),
            PlannedReadyDate = reader.GetDateTime(11),
            Status = reader.GetString(12),
            ManagerId = reader.GetInt32(13),
            ManagerName = reader.GetString(14)
        };
    }

    // Получение истории изменения статусов заказа
    public async Task<List<StatusHistoryDto>> GetHistoryAsync(int id)
    {
        var history = new List<StatusHistoryDto>();

        const string sql = """
        SELECT h.history_id, h.status_id, s.status_name,
               h.change_date, h.comment, h.employee_id, e.full_name
        FROM sales.order_status_history h
        JOIN dbo.order_status s ON s.status_id = h.status_id
        JOIN hr.employee e ON e.employee_id = h.employee_id
        WHERE h.order_id = @id
        ORDER BY h.change_date, h.history_id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заказа
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            history.Add(new StatusHistoryDto
            {
                HistoryId = reader.GetInt32(0),
                StatusId = reader.GetInt32(1),
                StatusName = reader.GetString(2),
                ChangeDate = reader.GetDateTime(3),
                Comment = reader.IsDBNull(4) ? null : reader.GetString(4),
                EmployeeId = reader.GetInt32(5),
                EmployeeName = reader.GetString(6)
            });
        }

        return history;
    }

    // Выдача готового заказа клиенту
    public async Task IssueAsync(int id)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @total_cost decimal(10,2),
                    @paid_amount decimal(18,2),
                    @status nvarchar(30),
                    @employee_id int;

            -- Получение сведений о заказе

            SELECT @total_cost = o.total_cost,
                   @paid_amount = c.paid_amount,
                   @status = c.status_name,
                   @employee_id = c.employee_id
            FROM sales.customer_order o
            JOIN sales.vw_order_context c ON c.order_id = o.order_id
            WHERE o.order_id = @id;

            -- Проверки

            IF @total_cost IS NULL
                THROW 50601, N'Заказ не найден', 1;

            IF @status IS NULL OR @status <> N'Готов'
                THROW 50603, N'Выдать можно только готовый заказ', 1;

            IF @paid_amount < @total_cost
                THROW 50604, N'Заказ еще не полностью оплачен', 1;

            -- Выдача заказа

            INSERT INTO sales.order_status_history
                (order_id, status_id, employee_id, comment)
            VALUES
                (@id, (SELECT status_id FROM dbo.order_status WHERE status_name = N'Выдан'),
                 @employee_id, N'Заказ выдан клиенту');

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

        // Передача идентификатора заказа
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Выполнение операции выдачи заказа
        await command.ExecuteNonQueryAsync();
    }
}