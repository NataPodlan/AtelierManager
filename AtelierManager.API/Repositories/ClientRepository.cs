using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;

namespace AtelierManager.API.Repositories;

public class ClientRepository
{
    private readonly DatabaseConnection _database;

    public ClientRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Получение списка клиентов
    public async Task<List<ClientListDto>> GetAllAsync(string? search, string? status)
    {
        var clients = new List<ClientListDto>();

        const string sql = """
        SELECT client_id, full_name, phone, email, status
        FROM sales.client
        WHERE (@search IS NULL
            OR full_name LIKE N'%' + @search + N'%'
            OR phone LIKE N'%' + @search + N'%'
            OR email LIKE N'%' + @search + N'%')
          AND (@status IS NULL OR status = @status)
        ORDER BY client_id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@search", SqlDbType.NVarChar, 150).Value = (object?)search ?? DBNull.Value;
        command.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = (object?)status ?? DBNull.Value;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            clients.Add(new ClientListDto
            {
                ClientId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.GetString(2),
                Email = reader.GetString(3),
                Status = reader.GetString(4)
            });
        }

        return clients;
    }

    // Получение сведений о клиенте
    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT client_id, full_name, birth_date, phone,
                   email, address, registration_date,
                   individual_measurements, status
            FROM sales.client
            WHERE client_id = @id;
            """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора клиента в качестве параметра запроса
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new ClientDto
        {
            ClientId = reader.GetInt32(0),
            FullName = reader.GetString(1),
            BirthDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2),
            Phone = reader.GetString(3),
            Email = reader.GetString(4),
            Address = reader.GetString(5),
            RegistrationDate = reader.GetDateTime(6),
            IndividualMeasurements = reader.IsDBNull(7) ? null : reader.GetString(7),
            Status = reader.GetString(8)
        };
    }

    // Изменение статуса клиента
    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        const string sql = """
        UPDATE sales.client
        SET status = @status
        WHERE client_id = @id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = status;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    // Получение заявок клиента
    public async Task<List<ClientApplicationDto>> GetApplicationsAsync(int id)
    {
        var applications = new List<ClientApplicationDto>();

        const string sql = """
        SELECT a.application_id, a.application_date, a.requirements,
               a.preferred_material, a.preferred_color,
               a.desired_deadline, a.model_id, m.model_name,
               s.status_name
        FROM sales.application a
        LEFT JOIN sales.model m ON m.model_id = a.model_id
        JOIN sales.vw_application_current_status s
            ON s.application_id = a.application_id
        WHERE a.client_id = @id
        ORDER BY a.application_date DESC, a.application_id DESC;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора клиента в качестве параметра запроса
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            applications.Add(new ClientApplicationDto
            {
                ApplicationId = reader.GetInt32(0),
                ApplicationDate = reader.GetDateTime(1),
                Requirements = reader.GetString(2),
                PreferredMaterial = reader.IsDBNull(3) ? null : reader.GetString(3),
                PreferredColor = reader.IsDBNull(4) ? null : reader.GetString(4),
                DesiredDeadline = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                ModelId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                ModelName = reader.IsDBNull(7) ? null : reader.GetString(7),
                Status = reader.GetString(8)
            });
        }

        return applications;
    }

    // Получение заказов клиента
    public async Task<List<ClientOrderDto>> GetOrdersAsync(int id)
    {
        var orders = new List<ClientOrderDto>();

        const string sql = """
        SELECT o.order_id, o.application_id, o.order_date,
               o.characteristics, o.material, o.color,
               o.total_cost, o.planned_ready_date, s.status_name
        FROM sales.customer_order o
        JOIN sales.application a ON a.application_id = o.application_id
        JOIN sales.vw_order_current_status s
            ON s.order_id = o.order_id
        WHERE a.client_id = @id
        ORDER BY o.order_date DESC, o.order_id DESC;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора клиента в качестве параметра запроса
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            orders.Add(new ClientOrderDto
            {
                OrderId = reader.GetInt32(0),
                ApplicationId = reader.GetInt32(1),
                OrderDate = reader.GetDateTime(2),
                Characteristics = reader.GetString(3),
                Material = reader.GetString(4),
                Color = reader.GetString(5),
                TotalCost = reader.GetDecimal(6),
                PlannedReadyDate = reader.GetDateTime(7),
                Status = reader.GetString(8)
            });
        }

        return orders;
    }
}