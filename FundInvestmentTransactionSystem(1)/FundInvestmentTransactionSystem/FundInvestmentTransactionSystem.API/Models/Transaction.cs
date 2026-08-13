using System.ComponentModel.DataAnnotations;

namespace FundInvestmentTransactionSystem.API.Models;

public class Transaction
{
    public int Id { get; set; }

    public int InvestmentId { get; set; }
    public Investment? Investment { get; set; }

    [Required, MaxLength(30)]
    public string TransactionType { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;
}
