namespace FundInvestmentTransactionSystem.API.DTOs;

public record TransactionDto(
    int Id,
    int InvestmentId,
    string? FundName,
    string? InvestorName,
    string TransactionType,
    decimal Amount,
    DateTime TransactionDate,
    string Description
);

public record CreateTransactionDto(
    int InvestmentId,
    string TransactionType,
    decimal Amount,
    DateTime TransactionDate,
    string Description
);
