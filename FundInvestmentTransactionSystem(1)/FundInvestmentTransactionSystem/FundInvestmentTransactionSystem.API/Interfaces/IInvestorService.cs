using FundInvestmentTransactionSystem.API.DTOs;

namespace FundInvestmentTransactionSystem.API.Interfaces;

public interface IInvestorService
{
    Task<IEnumerable<InvestorDto>> GetAllAsync();
    Task<InvestorDto?> GetByIdAsync(int id);
    Task<InvestorDto> CreateAsync(CreateInvestorDto dto);
}
