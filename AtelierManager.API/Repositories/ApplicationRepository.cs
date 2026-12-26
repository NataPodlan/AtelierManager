using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;

namespace AtelierManager.API.Repositories;

public class ApplicationRepository
{
    private readonly DatabaseConnection _database;

    public ApplicationRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Получение списка заявок
    public async Task<List<ApplicationListDto>> GetAllAsync(string? search, int? statusId, int? clientId, DateTime? dateFrom, DateTime? dateTo)
    {
        var applications = new List<ApplicationListDto>();

        const string sql = """
        SELECT a.application_id, a.application_date,
               a.client_id, c.full_name, a.model_id,
               m.model_name, a.desired_deadline, s.status_name
        FROM sales.application a
        JOIN sales.client c ON c.client_id = a.client_id
        LEFT JOIN sales.model m ON m.model_id = a.model_id
        JOIN sales.vw_application_current_status s ON s.application_id = a.application_id
        WHERE (@search IS NULL OR c.full_name LIKE N'%' + @search + N'%')
          AND (@status_id IS NULL OR s.status_id = @status_id)
          AND (@client_id IS NULL OR a.client_id = @client_id)
          AND (@date_from IS NULL OR CAST(a.application_date AS date) >= @date_from)
          AND (@date_to IS NULL OR CAST(a.application_date AS date) <= @date_to)
        ORDER BY a.application_date DESC, a.application_id DESC;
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
            applications.Add(new ApplicationListDto
            {
                ApplicationId = reader.GetInt32(0),
                ApplicationDate = reader.GetDateTime(1),
                ClientId = reader.GetInt32(2),
                ClientName = reader.GetString(3),
                ModelId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                ModelName = reader.IsDBNull(5) ? null : reader.GetString(5),
                DesiredDeadline = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                Status = reader.GetString(7)
            });
        }

        return applications;
    }

    // Получение подробных сведений о заявке
    public async Task<ApplicationDto?> GetByIdAsync(int id)
    {
        const string sql = """
        SELECT a.application_id, a.application_date,
               a.client_id, c.full_name, a.model_id,
               m.model_name, a.desired_deadline, s.status_name,
               a.requirements, a.preferred_material,
               a.preferred_color, a.sketch, c.status,
               o.order_id, c.individual_measurements
        FROM sales.application a
        JOIN sales.client c ON c.client_id = a.client_id
        LEFT JOIN sales.model m ON m.model_id = a.model_id
        JOIN sales.vw_application_current_status s ON s.application_id = a.application_id
        LEFT JOIN sales.customer_order o ON o.application_id = a.application_id
        WHERE a.application_id = @id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заявки
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new ApplicationDto
        {
            ApplicationId = reader.GetInt32(0),
            ApplicationDate = reader.GetDateTime(1),
            ClientId = reader.GetInt32(2),
            ClientName = reader.GetString(3),
            ModelId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
            ModelName = reader.IsDBNull(5) ? null : reader.GetString(5),
            DesiredDeadline = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
            Status = reader.GetString(7),
            Requirements = reader.GetString(8),
            PreferredMaterial = reader.IsDBNull(9) ? null : reader.GetString(9),
            PreferredColor = reader.IsDBNull(10) ? null : reader.GetString(10),
            Sketch = reader.IsDBNull(11) ? null : reader.GetString(11),
            ClientStatus = reader.GetString(12),
            OrderId = reader.IsDBNull(13) ? null : reader.GetInt32(13),
            IndividualMeasurements = reader.IsDBNull(14) ? null : reader.GetString(14)
        };
    }

    // Получение истории изменения статусов заявки
    public async Task<List<StatusHistoryDto>> GetHistoryAsync(int id)
    {
        var history = new List<StatusHistoryDto>();

        const string sql = """
        SELECT h.history_id, h.status_id, s.status_name,
               h.change_date, h.comment, h.employee_id, e.full_name
        FROM sales.application_status_history h
        JOIN dbo.application_status s ON s.status_id = h.status_id
        LEFT JOIN hr.employee e ON e.employee_id = h.employee_id
        WHERE h.application_id = @id
        ORDER BY h.change_date, h.history_id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заявки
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
                EmployeeId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                EmployeeName = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }

        return history;
    }

    // Одобрение заявки с оформлением заказа
    public async Task<int> ApproveAsync(int id, ApplicationApproveDto request)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @client_id int, @order_id int;

            SELECT @client_id = client_id
            FROM sales.application
            WHERE application_id = @id;

            -- Проверки

            IF @client_id IS NULL
                THROW 50001, N'Заявка не найдена', 1;

            IF NOT EXISTS (
                SELECT 1 FROM sales.vw_application_current_status
                WHERE application_id = @id AND status_name = N'Новая'
            )
                THROW 50003, N'Одобрять можно только новые заявки', 1;

            IF NOT EXISTS (
                SELECT 1 FROM hr.employee e
                JOIN hr.position p ON p.position_id = e.position_id
                WHERE e.employee_id = @employee_id AND p.position_name = N'Менеджер'
            )
                THROW 50002, N'Сотрудник не является менеджером', 1;

            IF EXISTS (
                SELECT 1 FROM sales.client 
                WHERE client_id = @client_id AND status = N'Черный список'
            )
                THROW 50004, N'Клиент находится в черном списке', 1;

            IF @planned_ready_date < CAST(GETDATE() AS date)
                THROW 50007, N'Некорректная плановая дата готовности', 1;

            -- Одобрение заявки

            INSERT INTO sales.application_status_history
                (application_id, status_id, employee_id, comment)
            VALUES
                (@id, (SELECT status_id FROM dbo.application_status WHERE status_name = N'Одобрена'),
                 @employee_id, @comment);

            -- Создание заказа

            INSERT INTO sales.customer_order
                (application_id, characteristics, material, color,
                 individual_measurements, sewing_features, total_cost, planned_ready_date)
            VALUES
                (@id, @characteristics, @material, @color,
                 @individual_measurements, @sewing_features, @total_cost, @planned_ready_date);

            -- Получение идентификатора созданного заказа

            SET @order_id = CAST(SCOPE_IDENTITY() AS int);

            COMMIT TRANSACTION;

            SELECT @order_id;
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
        command.Parameters.Add("@employee_id", SqlDbType.Int).Value = request.EmployeeId;
        command.Parameters.Add("@comment", SqlDbType.NVarChar, 300).Value = (object?)request.Comment ?? DBNull.Value;
        command.Parameters.Add("@characteristics", SqlDbType.NVarChar, 500).Value = request.Characteristics!;
        command.Parameters.Add("@material", SqlDbType.NVarChar, 100).Value = request.Material!;
        command.Parameters.Add("@color", SqlDbType.NVarChar, 50).Value = request.Color!;
        command.Parameters.Add("@individual_measurements", SqlDbType.NVarChar, 500).Value = request.IndividualMeasurements!;
        command.Parameters.Add("@sewing_features", SqlDbType.NVarChar, 500).Value = (object?)request.SewingFeatures ?? DBNull.Value;
        command.Parameters.Add("@planned_ready_date", SqlDbType.Date).Value = request.PlannedReadyDate!.Value.Date;

        // Передача стоимости заказа с указанием точности
        var costParameter = command.Parameters.Add("@total_cost", SqlDbType.Decimal);
        costParameter.Precision = 10;
        costParameter.Scale = 2;
        costParameter.Value = request.TotalCost!.Value;

        // Возврат идентификатора созданного заказа
        return (int)(await command.ExecuteScalarAsync())!;
    }

    // Отклонение заявки
    public async Task RejectAsync(int id, int employeeId, string? comment)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            -- Проверки

            IF NOT EXISTS (
                SELECT 1 FROM sales.application 
                WHERE application_id = @id
            )
                THROW 50001, N'Заявка не найдена', 1;

            IF NOT EXISTS (
                SELECT 1 FROM sales.vw_application_current_status
                WHERE application_id = @id AND status_name = N'Новая'
            )
                THROW 50003, N'Отклонять можно только новые заявки', 1;

            IF NOT EXISTS (
                SELECT 1 FROM hr.employee e
                JOIN hr.position p ON p.position_id = e.position_id
                WHERE e.employee_id = @employee_id AND p.position_name = N'Менеджер'
            )
                THROW 50002, N'Сотрудник не является менеджером', 1;

            -- Отклонение заявки

            INSERT INTO sales.application_status_history
                (application_id, status_id, employee_id, comment)
            VALUES
                (@id, (SELECT status_id FROM dbo.application_status WHERE status_name = N'Отклонена'),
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
        command.Parameters.Add("@employee_id", SqlDbType.Int).Value = employeeId;
        command.Parameters.Add("@comment", SqlDbType.NVarChar, 300).Value = (object?)comment ?? DBNull.Value;

        // Выполнение операции отклонения заявки
        await command.ExecuteNonQueryAsync();
    }
}