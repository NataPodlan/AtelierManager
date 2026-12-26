using System.Data;
using AtelierManager.API.Data;
using AtelierManager.API.DTOs;
using AtelierManager.API.Models;

namespace AtelierManager.API.Repositories;

public class ProductionRepository
{
    private readonly DatabaseConnection _database;

    public ProductionRepository(DatabaseConnection database)
    {
        _database = database;
    }

    // Получение списка производственных сотрудников
    public async Task<List<EmployeeDto>> GetEmployeesAsync()
    {
        var employees = new List<EmployeeDto>();

        const string sql = """
        SELECT e.employee_id, e.full_name, p.position_name
        FROM hr.employee e
        JOIN hr.position p ON p.position_id = e.position_id
        WHERE p.position_name IN (N'Раскройщик', N'Швея')
        ORDER BY p.position_name, e.full_name;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Получение результата
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            employees.Add(new EmployeeDto
            {
                EmployeeId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                PositionName = reader.GetString(2)
            });
        }

        return employees;
    }

    // Формирование производственного задания
    public async Task<int> CreateAsync(ProductionTask task, int cutterId, int seamstressId)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @existing_order_id int,
                    @paid_amount decimal(18,2),
                    @status nvarchar(30),
                    @employee_id int,
                    @task_id int,
                    @current_date datetime2(0) = GETDATE();

            -- Получение сведений о заказе

            SELECT @existing_order_id = order_id,
                   @paid_amount = paid_amount,
                   @status = status_name,
                   @employee_id = employee_id
            FROM sales.vw_order_context
            WHERE order_id = @order_id;

            -- Проверки

            IF @existing_order_id IS NULL
                THROW 50401, N'Заказ не найден', 1;

            IF @status IS NULL OR @status <> N'Ожидает предоплаты'
                THROW 50403, N'Передача заказа в производство запрещена', 1;

            IF @paid_amount <= 0
                THROW 50405, N'Необходимо внести оплату', 1;

            IF NOT EXISTS (
                SELECT 1 FROM hr.employee e
                JOIN hr.position p ON p.position_id = e.position_id
                WHERE e.employee_id = @cutter_id AND p.position_name = N'Раскройщик'
            )
                THROW 50406, N'Некорректно выбран раскройщик', 1;

            IF NOT EXISTS (
                SELECT 1 FROM hr.employee e
                JOIN hr.position p ON p.position_id = e.position_id
                WHERE e.employee_id = @seamstress_id AND p.position_name = N'Швея'
            )
                THROW 50407, N'Некорректно выбрана швея', 1;

            -- Создание производственного задания

            INSERT INTO production.production_task
                (creation_date, instructions, transfer_to_production_date, order_id)
            VALUES
                (@current_date, @instructions, @current_date, @order_id);

            -- Получение идентификатора созданного задания

            SET @task_id = CAST(SCOPE_IDENTITY() AS int);

            -- Назначение исполнителей на производственные этапы

            INSERT INTO production.stage_assignment
                (stage_name, task_id, employee_id)
            VALUES
                (N'Раскрой', @task_id, @cutter_id),
                (N'Пошив', @task_id, @seamstress_id);

            -- Изменение статуса заказа

            INSERT INTO sales.order_status_history
                (order_id, status_id, employee_id, comment)
            VALUES
                (@order_id, (SELECT status_id FROM dbo.order_status WHERE status_name = N'В производстве'),
                 @employee_id, N'Заказ передан в производство');

            COMMIT TRANSACTION;

            SELECT @task_id;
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
        command.Parameters.Add("@order_id", SqlDbType.Int).Value = task.OrderId;
        command.Parameters.Add("@cutter_id", SqlDbType.Int).Value = cutterId;
        command.Parameters.Add("@seamstress_id", SqlDbType.Int).Value = seamstressId;
        command.Parameters.Add("@instructions", SqlDbType.NVarChar, 500).Value = task.Instructions;

        // Возврат идентификатора созданного задания
        return (int)(await command.ExecuteScalarAsync())!;
    }

    // Получение производственного задания и этапов его выполнения
    public async Task<ProductionTaskDto?> GetByOrderAsync(int orderId)
    {
        const string sql = """
        SELECT task_id, order_id, creation_date,
               instructions, transfer_to_production_date
        FROM production.production_task
        WHERE order_id = @order_id;

        SELECT a.assignment_id, a.stage_name, a.employee_id,
               e.full_name, a.start_date, a.end_date
        FROM production.stage_assignment a
        JOIN production.production_task t ON t.task_id = a.task_id
        JOIN hr.employee e ON e.employee_id = a.employee_id
        WHERE t.order_id = @order_id
        ORDER BY CASE a.stage_name
            WHEN N'Раскрой' THEN 1
            WHEN N'Пошив' THEN 2
        END;
        """;

        // Подключение к БД и выполнение команды
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        // Передача идентификатора заказа
        command.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;

        // Получение сведений о производственном задании
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        var task = new ProductionTaskDto
        {
            TaskId = reader.GetInt32(0),
            OrderId = reader.GetInt32(1),
            CreationDate = reader.GetDateTime(2),
            Instructions = reader.GetString(3),
            TransferToProductionDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4)
        };

        // Переход к результату второго SQL-запроса
        await reader.NextResultAsync();

        // Получение списка производственных этапов
        while (await reader.ReadAsync())
        {
            task.Stages.Add(new StageAssignmentDto
            {
                AssignmentId = reader.GetInt32(0),
                StageName = reader.GetString(1),
                EmployeeId = reader.GetInt32(2),
                EmployeeName = reader.GetString(3),
                StartDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                EndDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
            });
        }

        return task;
    }

    // Регистрация начала или завершения производственного этапа
    public async Task ChangeStageAsync(int id, bool complete)
    {
        const string sql = """
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @task_id int,
                    @stage_name nvarchar(30),
                    @start_date date,
                    @end_date date,
                    @status nvarchar(30);

            -- Получение сведений о производственном этапе

            SELECT @task_id = a.task_id,
                   @stage_name = a.stage_name,
                   @start_date = a.start_date,
                   @end_date = a.end_date,
                   @status = s.status_name
            FROM production.stage_assignment a
            JOIN production.production_task t ON t.task_id = a.task_id
            JOIN sales.vw_order_current_status s ON s.order_id = t.order_id
            WHERE a.assignment_id = @id;

            -- Проверки

            IF @task_id IS NULL
                THROW 50501, N'Этап производства не найден', 1;

            IF @status <> N'В производстве'
                THROW 50502, N'Заказ не находится в производстве', 1;

            -- Регистрация начала этапа

            IF @complete = 0
            BEGIN
                IF @start_date IS NOT NULL
                    THROW 50503, N'Этап уже начат', 1;

                IF @stage_name = N'Пошив' AND NOT EXISTS (
                    SELECT 1 FROM production.stage_assignment
                    WHERE task_id = @task_id
                      AND stage_name = N'Раскрой'
                      AND end_date IS NOT NULL
                )
                    THROW 50504, N'Сначала необходимо завершить раскрой', 1;

                UPDATE production.stage_assignment
                SET start_date = CAST(GETDATE() AS date)
                WHERE assignment_id = @id;
            END
            ELSE
            BEGIN
                -- Регистрация завершения этапа
                IF @start_date IS NULL
                    THROW 50505, N'Этап еще не начат', 1;

                IF @end_date IS NOT NULL
                    THROW 50506, N'Этап уже завершен', 1;

                UPDATE production.stage_assignment
                SET end_date = CAST(GETDATE() AS date)
                WHERE assignment_id = @id;
            END;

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
        command.Parameters.Add("@complete", SqlDbType.Bit).Value = complete;

        // Выполнение операции изменения этапа
        await command.ExecuteNonQueryAsync();
    }
}