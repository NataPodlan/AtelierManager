using System.Data;
using AtelierManager.API.Data;

namespace AtelierManager.API.Repositories;

public class CategoryRepository
{
    private readonly DatabaseConnection _database;

    public CategoryRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Определение существования категории
    public async Task<bool> ExistsAsync(int id)
    {
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.model_category
            WHERE category_id = @id;
            """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора категории
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        return (int)(await command.ExecuteScalarAsync())! > 0;
    }
}