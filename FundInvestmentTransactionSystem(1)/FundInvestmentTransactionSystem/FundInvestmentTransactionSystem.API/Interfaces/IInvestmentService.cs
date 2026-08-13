using FundInvestmentTransactionSystem.API.DTOs;

namespace FundInvestmentTransactionSystem.API.Interfaces;

public interface IInvestmentService
{
    Task<IEnumerable<InvestmentDto>> GetAllAsync();
    Task<InvestmentDto?> GetByIdAsync(int id);
    Task<InvestmentDto> CreateAsync(CreateInvestmentDto dto);
}
