using FundInvestmentTransactionSystem.API.DTOs;

namespace FundInvestmentTransactionSystem.API.Interfaces;

public interface ITransactionService
{
    Task<IEnumerable<TransactionDto>> GetAllAsync();
    Task<TransactionDto> CreateAsync(CreateTransactionDto dto);
}
