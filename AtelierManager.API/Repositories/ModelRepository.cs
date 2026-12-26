using System.Data;
using Microsoft.Data.SqlClient;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;
using AtelierManager.API.Models;

namespace AtelierManager.API.Repositories;

public class ModelRepository
{
    private readonly DatabaseConnection _database;

    public ModelRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Получение списка моделей
    public async Task<List<ModelDto>> GetAllAsync(string? search, int? categoryId)
    {
        var models = new List<ModelDto>();

        string sql = """
            SELECT m.model_id, m.model_name, m.description, m.sketch,
                   m.recommended_materials, m.base_price, m.category_id, c.category_name
            FROM sales.model m
            JOIN dbo.model_category c ON c.category_id = m.category_id
            WHERE (@search IS NULL OR m.model_name LIKE N'%' + @search + N'%')
              AND (@category_id IS NULL OR m.category_id = @category_id)
            ORDER BY m.model_id;
            """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров
        command.Parameters.Add("@search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
        command.Parameters.Add("@category_id", SqlDbType.Int).Value = (object?)categoryId ?? DBNull.Value;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            models.Add(ReadModel(reader));
        }

        return models;
    }

    // Получение сведений о модели
    public async Task<ModelDto?> GetByIdAsync(int id)
    {
        string sql = """
            SELECT m.model_id, m.model_name, m.description, m.sketch,
                   m.recommended_materials, m.base_price, m.category_id, c.category_name
            FROM sales.model m
            JOIN dbo.model_category c ON c.category_id = m.category_id
            WHERE m.model_id = @id;
            """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadModel(reader);
    }

    // Формирование объекта модели по результатам запроса
    private static ModelDto ReadModel(SqlDataReader reader)
    {
        return new ModelDto
        {
            ModelId = reader.GetInt32(0),
            ModelName = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            Sketch = reader.IsDBNull(3) ? null : reader.GetString(3),
            RecommendedMaterials = reader.IsDBNull(4) ? null : reader.GetString(4),
            BasePrice = reader.GetDecimal(5),
            CategoryId = reader.GetInt32(6),
            CategoryName = reader.GetString(7)
        };
    }

    // Добавление модели
    public async Task<int> CreateAsync(ClothingModel model)
    {
        const string sql = """
        INSERT INTO sales.model (model_name, description, sketch, recommended_materials, base_price, category_id)
        OUTPUT INSERTED.model_id
        VALUES (@model_name, @description, @sketch, @recommended_materials, @base_price, @category_id);
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров модели
        AddModelParameters(command, model);

        return (int)(await command.ExecuteScalarAsync())!;
    }

    // Формирование параметров SQL-запроса
    private static void AddModelParameters(SqlCommand command, ClothingModel model)
    {
        command.Parameters.Add("@model_name", SqlDbType.NVarChar, 100).Value = model.ModelName;
        command.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value = (object?)model.Description ?? DBNull.Value;
        command.Parameters.Add("@sketch", SqlDbType.NVarChar, 255).Value = (object?)model.Sketch ?? DBNull.Value;
        command.Parameters.Add("@recommended_materials", SqlDbType.NVarChar, 500).Value = (object?)model.RecommendedMaterials ?? DBNull.Value;

        var price = command.Parameters.Add("@base_price", SqlDbType.Decimal);
        price.Precision = 10;
        price.Scale = 2;
        price.Value = model.BasePrice;

        command.Parameters.Add("@category_id", SqlDbType.Int).Value = model.CategoryId;
    }

    // Изменение сведений о модели
    public async Task<bool> UpdateAsync(ClothingModel model)
    {
        const string sql = """
        UPDATE sales.model
        SET model_name = @model_name,
            description = @description,
            sketch = @sketch,
            recommended_materials = @recommended_materials,
            base_price = @base_price,
            category_id = @category_id
        WHERE model_id = @id;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача параметров
        AddModelParameters(command, model);
        command.Parameters.Add("@id", SqlDbType.Int).Value = model.ModelId;

        return await command.ExecuteNonQueryAsync() > 0;
    }
}