using AtelierManager.API.DTOs;
using AtelierManager.API.Models;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class ProductionService
{
    private readonly ProductionRepository _repository;

    public ProductionService(ProductionRepository repository)
    {
        _repository = repository;
    }

    // Получение списка производственных сотрудников
    public async Task<List<EmployeeDto>> GetEmployeesAsync()
    {
        return await _repository.GetEmployeesAsync();
    }

    // Формирование производственного задания
    public async Task<int> CreateAsync(ProductionRequestDto request)
    {
        var task = new ProductionTask
        {
            OrderId = request.OrderId,
            Instructions = request.Instructions.Trim()
        };

        return await _repository.CreateAsync(task, request.CutterId, request.SeamstressId);
    }

    // Получение производственного задания и этапов его выполнения
    public async Task<ProductionTaskDto?> GetByOrderAsync(int orderId)
    {
        var task = await _repository.GetByOrderAsync(orderId);

        if (task == null)
        {
            return null;
        }

        // Определение текущего статуса каждого этапа
        foreach (var stage in task.Stages)
        {
            if (stage.EndDate.HasValue)
            {
                stage.Status = "Завершен";
            }
            else if (stage.StartDate.HasValue)
            {
                stage.Status = "Выполняется";
            }
            else
            {
                stage.Status = "Не начат";
            }
        }

        return task;
    }

    // Регистрация начала этапа
    public async Task StartStageAsync(int id)
    {
        await _repository.ChangeStageAsync(id, false);
    }

    // Регистрация завершения этапа
    public async Task CompleteStageAsync(int id)
    {
        await _repository.ChangeStageAsync(id, true);
    }
}