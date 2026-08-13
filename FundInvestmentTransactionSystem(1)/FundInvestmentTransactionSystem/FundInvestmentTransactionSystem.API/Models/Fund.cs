using System.ComponentModel.DataAnnotations;

namespace FundInvestmentTransactionSystem.API.Models;

public class Fund
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string FundName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string FundType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    [Range(0, double.MaxValue)]
    public decimal TotalValue { get; set; }

    public ICollection<Investment> Investments { get; set; } = new List<Investment>();
}
