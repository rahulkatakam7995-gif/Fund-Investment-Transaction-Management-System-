namespace FundInvestmentTransactionSystem.API.DTOs;

public record FundDto(int Id, string FundName, string FundType, DateTime StartDate, decimal TotalValue);

public record CreateFundDto(string FundName, string FundType, DateTime StartDate, decimal TotalValue);
