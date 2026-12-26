namespace AtelierManager.API.DTOs;

public class MonthlyRevenueDto
{
    public int Year { get; set; }

    public int Month { get; set; }

    public decimal PrepaymentAmount { get; set; }

    public decimal FinalPaymentAmount { get; set; }

    public decimal TotalIncome { get; set; }

    public decimal RefundAmount { get; set; }

    public decimal Revenue { get; set; }
}