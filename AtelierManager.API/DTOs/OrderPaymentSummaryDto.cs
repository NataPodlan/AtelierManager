namespace AtelierManager.API.DTOs;

public class OrderPaymentSummaryDto
{
    public int OrderId { get; set; }
    public decimal TotalCost { get; set; }
    public decimal PrepaymentAmount { get; set; }
    public decimal FinalPaymentAmount { get; set; }
    public decimal RefundAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public bool IsFullyPaid { get; set; }

    public List<PaymentDto> Payments { get; set; } = new();
}
