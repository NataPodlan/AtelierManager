using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;
using AtelierManager.API.Models;

namespace AtelierManager.API.Repositories;

public class PaymentRepository
{
    private readonly DatabaseConnection _database;

    public PaymentRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Регистрация платежа по заказу
    public async Task<int> CreateAsync(Payment payment)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @total_cost decimal(10,2),
                    @paid_amount decimal(18,2),
                    @remaining_amount decimal(18,2),
                    @status nvarchar(30),
                    @employee_id int,
                    @payment_id int;

            -- Получение сведений о заказе

            SELECT @total_cost = o.total_cost,
                   @paid_amount = c.paid_amount,
                   @status = c.status_name,
                   @employee_id = c.employee_id
            FROM sales.customer_order o
            JOIN sales.vw_order_context c ON c.order_id = o.order_id
            WHERE o.order_id = @order_id;

            -- Проверки

            IF @total_cost IS NULL
                THROW 50301, N'Заказ не найден', 1;

            IF @status IS NULL
               OR @status NOT IN (N'Ожидает предоплаты', N'В производстве', N'Готов')
               OR (@payment_type = N'Предоплата' AND @status = N'Готов')
                THROW 50303, N'Оплата заказа в текущем статусе запрещена', 1;

            -- Расчет остатка задолженности

            SET @remaining_amount = @total_cost - @paid_amount;
            IF @amount > @remaining_amount
                THROW 50305, N'Сумма платежа превышает остаток задолженности', 1;

            -- Проверка суммы окончательного расчета
            IF @payment_type = N'Окончательный расчет' AND @amount <> @remaining_amount
                THROW 50306, N'Окончательный расчет должен полностью погашать задолженность', 1;

            -- Создание платежа
            INSERT INTO sales.payment
                (order_id, amount, payment_method, payment_type)
            VALUES
                (@order_id, @amount, @payment_method, @payment_type);

            -- Получение идентификатора созданного платежа

            SET @payment_id = CAST(SCOPE_IDENTITY() AS int);

            -- Присвоение платежу статуса «Проведен»

            INSERT INTO sales.payment_status_history
                (payment_id, status_id, employee_id, comment)
            VALUES
                (@payment_id, (SELECT status_id FROM dbo.payment_status WHERE status_name = N'Проведен'),
                 @employee_id, N'Платеж зарегистрирован');

            COMMIT TRANSACTION;

            SELECT @payment_id;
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
        command.Parameters.Add("@order_id", SqlDbType.Int).Value = payment.OrderId;
        command.Parameters.Add("@payment_method", SqlDbType.NVarChar, 50).Value = payment.PaymentMethod;
        command.Parameters.Add("@payment_type", SqlDbType.NVarChar, 30).Value = payment.PaymentType;

        // Передача суммы платежа с указанием точности
        var amountParameter = command.Parameters.Add("@amount", SqlDbType.Decimal);
        amountParameter.Precision = 10;
        amountParameter.Scale = 2;
        amountParameter.Value = payment.Amount;

        // Возврат идентификатора созданного платежа
        return (int)(await command.ExecuteScalarAsync())!;
    }

    // Получение списка платежей по заказу
    public async Task<List<PaymentDto>> GetByOrderAsync(int orderId)
    {
        var payments = new List<PaymentDto>();

        const string sql = """
        SELECT p.payment_id, p.order_id, p.payment_date,
               p.amount, p.payment_method, p.payment_type,
               p.request_id, s.status_name
        FROM sales.payment p
        JOIN sales.vw_payment_current_status s ON s.payment_id = p.payment_id
        WHERE p.order_id = @order_id
        ORDER BY p.payment_date, p.payment_id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заказа
        command.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            payments.Add(new PaymentDto
            {
                PaymentId = reader.GetInt32(0),
                OrderId = reader.GetInt32(1),
                PaymentDate = reader.GetDateTime(2),
                Amount = reader.GetDecimal(3),
                PaymentMethod = reader.GetString(4),
                PaymentType = reader.GetString(5),
                RequestId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                Status = reader.GetString(7)
            });
        }

        return payments;
    }
}