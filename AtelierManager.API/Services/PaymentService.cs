using AtelierManager.API.DTOs;
using AtelierManager.API.Models;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class PaymentService
{
    private readonly PaymentRepository _repository;
    private readonly OrderRepository _orderRepository;

    public PaymentService(PaymentRepository repository, OrderRepository orderRepository)
    {
        _repository = repository;
        _orderRepository = orderRepository;
    }

    // Регистрация платежа по заказу
    public async Task<int> CreateAsync(PaymentRequestDto request)
    {
        // Проверка точности суммы платежа
        if (decimal.Round(request.Amount!.Value, 2) != request.Amount.Value)
        {
            throw new ArgumentException("Сумма должна содержать не более двух знаков после запятой");
        }

        string method = request.PaymentMethod.Trim();
        string type = request.PaymentType.Trim();

        // Проверка способа оплаты
        if (method != "Наличный" && method != "Безналичный")
        {
            throw new ArgumentException("Некорректный способ оплаты");
        }

        // Проверка типа платежа
        if (type != "Предоплата" && type != "Окончательный расчет")
        {
            throw new ArgumentException("Некорректный тип платежа");
        }

        // Формирование объекта платежа
        var payment = new Payment
        {
            OrderId = request.OrderId,
            Amount = request.Amount.Value,
            PaymentMethod = method,
            PaymentType = type
        };

        return await _repository.CreateAsync(payment);
    }

    // Получение сведений о платежах и состоянии оплаты заказа
    public async Task<OrderPaymentSummaryDto?> GetByOrderAsync(int orderId)
    {
        // Получение сведений о заказе
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
        {
            return null;
        }

        // Получение всех платежей по заказу
        var payments = await _repository.GetByOrderAsync(orderId);

        // Отбор проведенных платежей
        var conductedPayments = payments.Where(p => p.Status == "Проведен").ToList();

        // Расчет сумм платежей по типам
        decimal prepaymentAmount = conductedPayments.Where(p => p.PaymentType == "Предоплата").Sum(p => p.Amount);
        decimal finalPaymentAmount = conductedPayments.Where(p => p.PaymentType == "Окончательный расчет").Sum(p => p.Amount);
        decimal refundAmount = conductedPayments.Where(p => p.PaymentType == "Возврат средств").Sum(p => p.Amount);

        // Расчет фактически оплаченной суммы
        decimal paidAmount = prepaymentAmount + finalPaymentAmount - refundAmount;

        // Формирование сводных сведений об оплате заказа
        return new OrderPaymentSummaryDto
        {
            OrderId = orderId,
            TotalCost = order.TotalCost,
            PrepaymentAmount = prepaymentAmount,
            FinalPaymentAmount = finalPaymentAmount,
            RefundAmount = refundAmount,
            PaidAmount = paidAmount,
            RemainingAmount = order.Status == "Отменен" ? 0 : Math.Max(0, order.TotalCost - paidAmount),
            IsFullyPaid = paidAmount >= order.TotalCost,
            Payments = payments
        };
    }
}