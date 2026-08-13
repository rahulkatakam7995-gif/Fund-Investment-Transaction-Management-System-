namespace FundInvestmentTransactionSystem.API.DTOs;

public record InvestorDto(int Id, string Name, string Email, string Phone);

public record CreateInvestorDto(string Name, string Email, string Phone);
