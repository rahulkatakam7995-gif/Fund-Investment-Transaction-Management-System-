using System.ComponentModel.DataAnnotations;

namespace FundInvestmentTransactionSystem.API.Models;

public class Investment
{
    public int Id { get; set; }

    public int InvestorId { get; set; }
    public Investor? Investor { get; set; }

    public int FundId { get; set; }
    public Fund? Fund { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    public DateTime InvestmentDate { get; set; } = DateTime.UtcNow;

    [Range(0, double.MaxValue)]
    public decimal CurrentValue { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
