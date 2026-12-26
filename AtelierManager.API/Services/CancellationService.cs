using AtelierManager.API.DTOs;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class CancellationService
{
    private readonly CancellationRepository _repository;

    public CancellationService(CancellationRepository repository)
    {
        _repository = repository;
    }

    // Получение списка запросов на отмену заказов
    public async Task<List<CancellationListDto>> GetAllAsync(string? status)
    {
        status = string.IsNullOrWhiteSpace(status) ? null : status.Trim();

        // Проверка допустимого значения статуса
        if (status != null && status != "На рассмотрении" && status != "Одобрен" && status != "Отклонен")
        {
            throw new ArgumentException("Некорректный статус запроса на отмену");
        }

        return await _repository.GetAllAsync(status);
    }

    // Получение сведений о запросе на отмену заказа
    public async Task<CancellationDto?> GetByOrderAsync(int orderId)
    {
        return await _repository.GetByOrderAsync(orderId);
    }

    // Одобрение запроса на отмену заказа
    public async Task ApproveAsync(int id, CancellationApproveDto request)
    {
        decimal refundAmount = request.RefundAmount!.Value;

        // Проверка точности суммы возврата
        if (decimal.Round(refundAmount, 2) != refundAmount)
        {
            throw new ArgumentException("Сумма возврата должна содержать не более двух знаков после запятой");
        }

        string? paymentMethod = request.PaymentMethod?.Trim();

        // Проверка способа возврата денежных средств
        if (refundAmount > 0 && paymentMethod != "Наличный" && paymentMethod != "Безналичный")
        {
            throw new ArgumentException("Необходимо указать корректный способ возврата");
        }

        string? comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();

        await _repository.ApproveAsync(id, refundAmount, paymentMethod, comment);
    }

    // Отклонение запроса на отмену заказа
    public async Task RejectAsync(int id, CancellationRejectDto request)
    {
        await _repository.RejectAsync(id, request.Comment.Trim());
    }
}