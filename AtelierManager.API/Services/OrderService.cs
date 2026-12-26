using AtelierManager.API.DTOs;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class OrderService
{
    private readonly OrderRepository _repository;

    public OrderService(OrderRepository repository)
    {
        _repository = repository;
    }

    // Получение списка заказов
    public async Task<List<OrderListDto>> GetAllAsync(string? search, int? statusId, int? clientId, DateTime? dateFrom, DateTime? dateTo)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

        dateFrom = dateFrom?.Date;
        dateTo = dateTo?.Date;

        // Проверка корректности периода
        if (dateFrom > dateTo)
        {
            throw new ArgumentException("Начальная дата не может быть позже конечной");
        }

        return await _repository.GetAllAsync(search, statusId, clientId, dateFrom, dateTo);
    }

    // Получение сведений о заказе
    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    // Получение истории изменения статусов заказа
    public async Task<List<StatusHistoryDto>?> GetHistoryAsync(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return null;
        }

        return await _repository.GetHistoryAsync(id);
    }

    // Выдача готового заказа клиенту
    public async Task IssueAsync(int id)
    {
        await _repository.IssueAsync(id);
    }
}