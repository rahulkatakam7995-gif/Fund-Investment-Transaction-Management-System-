namespace FundInvestmentTransactionSystem.API.DTOs;

public record InvestmentDto(
    int Id,
    int InvestorId,
    string? InvestorName,
    int FundId,
    string? FundName,
    decimal Amount,
    DateTime InvestmentDate,
    decimal CurrentValue
);

public record CreateInvestmentDto(
    int InvestorId,
    int FundId,
    decimal Amount,
    DateTime InvestmentDate,
    decimal CurrentValue
);
