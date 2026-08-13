using System.ComponentModel.DataAnnotations;

namespace FundInvestmentTransactionSystem.API.Models;

public class Investor
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    public ICollection<Investment> Investments { get; set; } = new List<Investment>();
}
