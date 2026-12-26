using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;

namespace AtelierManager.API.Repositories;

public class AnalyticsRepository
{
    private readonly DatabaseConnection _database;

    public AnalyticsRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Определение наиболее востребованных моделей одежды
    public async Task<List<ModelPopularityDto>> GetPopularModelsAsync(DateTime dateFrom, DateTime dateTo, int top)
    {
        var models = new List<ModelPopularityDto>();

        const string sql = """
        SELECT TOP (@top)
               m.model_id, m.model_name, c.category_name,
               COUNT(*) AS order_count
        FROM sales.customer_order o
        JOIN sales.application a ON a.application_id = o.application_id
        JOIN sales.model m ON m.model_id = a.model_id
        JOIN dbo.model_category c ON c.category_id = m.category_id
        JOIN sales.vw_order_current_status s ON s.order_id = o.order_id
        WHERE CAST(o.order_date AS date) BETWEEN @date_from AND @date_to
          AND s.status_name <> N'Отменен'
        GROUP BY m.model_id, m.model_name, c.category_name
        ORDER BY order_count DESC, m.model_id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров
        command.Parameters.Add("@date_from", SqlDbType.Date).Value = dateFrom;
        command.Parameters.Add("@date_to", SqlDbType.Date).Value = dateTo;
        command.Parameters.Add("@top", SqlDbType.Int).Value = top;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            models.Add(new ModelPopularityDto
            {
                ModelId = reader.GetInt32(0),
                ModelName = reader.GetString(1),
                CategoryName = reader.GetString(2),
                OrderCount = reader.GetInt32(3)
            });
        }

        return models;
    }

    // Анализ выручки ателье по месяцам
    public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(DateTime dateFrom, DateTime dateTo)
    {
        var revenue = new List<MonthlyRevenueDto>();

        const string sql = """
        SELECT YEAR(payment_date) AS payment_year,
               MONTH(payment_date) AS payment_month,
               SUM(CASE WHEN payment_type = N'Предоплата' THEN amount ELSE 0 END) AS prepayment_amount,
               SUM(CASE WHEN payment_type = N'Окончательный расчет' THEN amount ELSE 0 END) AS final_payment_amount,
               SUM(CASE WHEN payment_type = N'Возврат средств' THEN amount ELSE 0 END) AS refund_amount,
               SUM(signed_amount) AS revenue
        FROM sales.vw_conducted_payment
        WHERE CAST(payment_date AS date) BETWEEN @date_from AND @date_to
        GROUP BY YEAR(payment_date), MONTH(payment_date)
        ORDER BY payment_year, payment_month;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача границ анализируемого периода
        command.Parameters.Add("@date_from", SqlDbType.Date).Value = dateFrom;
        command.Parameters.Add("@date_to", SqlDbType.Date).Value = dateTo;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            revenue.Add(new MonthlyRevenueDto
            {
                Year = reader.GetInt32(0),
                Month = reader.GetInt32(1),
                PrepaymentAmount = reader.GetDecimal(2),
                FinalPaymentAmount = reader.GetDecimal(3),
                TotalIncome = reader.GetDecimal(2) + reader.GetDecimal(3),
                RefundAmount = reader.GetDecimal(4),
                Revenue = reader.GetDecimal(5)
            });
        }

        return revenue;
    }
}