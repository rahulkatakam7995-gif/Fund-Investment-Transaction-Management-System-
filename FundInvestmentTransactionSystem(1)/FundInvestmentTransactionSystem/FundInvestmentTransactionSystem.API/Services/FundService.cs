using FundInvestmentTransactionSystem.API.Data;
using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using FundInvestmentTransactionSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FundInvestmentTransactionSystem.API.Services;

public class FundService(ApplicationDbContext db) : IFundService
{
    public async Task<IEnumerable<FundDto>> GetAllAsync() =>
        await db.Funds.AsNoTracking()
            .OrderBy(f => f.Id)
            .Select(f => new FundDto(f.Id, f.FundName, f.FundType, f.StartDate, f.TotalValue))
            .ToListAsync();

    public async Task<FundDto?> GetByIdAsync(int id) =>
        await db.Funds.AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new FundDto(f.Id, f.FundName, f.FundType, f.StartDate, f.TotalValue))
            .FirstOrDefaultAsync();

    public async Task<FundDto> CreateAsync(CreateFundDto dto)
    {
        var fund = new Fund
        {
            FundName = dto.FundName,
            FundType = dto.FundType,
            StartDate = dto.StartDate,
            TotalValue = dto.TotalValue
        };

        db.Funds.Add(fund);
        await db.SaveChangesAsync();

        return new FundDto(fund.Id, fund.FundName, fund.FundType, fund.StartDate, fund.TotalValue);
    }
}
