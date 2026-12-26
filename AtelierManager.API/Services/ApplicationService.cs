using AtelierManager.API.DTOs;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class ApplicationService
{
    private readonly ApplicationRepository _repository;

    public ApplicationService(ApplicationRepository repository)
    {
        _repository = repository;
    }

    // Получение списка заявок
    public async Task<List<ApplicationListDto>> GetAllAsync(string? search, int? statusId, int? clientId, DateTime? dateFrom, DateTime? dateTo)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        dateFrom = dateFrom?.Date;
        dateTo = dateTo?.Date;

        if (dateFrom > dateTo)
        {
            throw new ArgumentException("Начальная дата не может быть позже конечной");
        }

        return await _repository.GetAllAsync(search, statusId, clientId, dateFrom, dateTo);
    }

    // Получение сведений о заявке
    public async Task<ApplicationDto?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    // Получение истории состояний заявки
    public async Task<List<StatusHistoryDto>?> GetHistoryAsync(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return null;
        }

        return await _repository.GetHistoryAsync(id);
    }

    // Одобрение заявки с оформлением заказа
    public async Task<int> ApproveAsync(int id, ApplicationApproveDto request)
    {
        if (decimal.Round(request.TotalCost!.Value, 2) != request.TotalCost.Value)
        {
            throw new ArgumentException("Стоимость должна содержать не более двух знаков после запятой");
        }

        request.Characteristics = request.Characteristics!.Trim();
        request.Material = request.Material!.Trim();
        request.Color = request.Color!.Trim();
        request.IndividualMeasurements = request.IndividualMeasurements!.Trim();
        request.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
        request.SewingFeatures = string.IsNullOrWhiteSpace(request.SewingFeatures) ? null : request.SewingFeatures.Trim();

        return await _repository.ApproveAsync(id, request);
    }

    // Отклонение заявки
    public async Task RejectAsync(int id, ApplicationDecisionDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            throw new ArgumentException("Необходимо указать причину отклонения заявки");
        }

        await _repository.RejectAsync(id, request.EmployeeId, request.Comment.Trim());
    }
}