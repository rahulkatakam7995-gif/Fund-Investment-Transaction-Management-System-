using FundInvestmentTransactionSystem.API.DTOs;

namespace FundInvestmentTransactionSystem.API.Interfaces;

public interface IFundService
{
    Task<IEnumerable<FundDto>> GetAllAsync();
    Task<FundDto?> GetByIdAsync(int id);
    Task<FundDto> CreateAsync(CreateFundDto dto);
}
