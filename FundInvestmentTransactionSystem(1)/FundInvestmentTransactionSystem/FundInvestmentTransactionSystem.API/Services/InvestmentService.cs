using FundInvestmentTransactionSystem.API.Data;
using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using FundInvestmentTransactionSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FundInvestmentTransactionSystem.API.Services;

public class InvestmentService(ApplicationDbContext db) : IInvestmentService
{
    public async Task<IEnumerable<InvestmentDto>> GetAllAsync() =>
        await db.Investments
            .Include(i => i.Investor)
            .Include(i => i.Fund)
            .AsNoTracking()
            .OrderBy(i => i.Id)
            .Select(i => new InvestmentDto(
                i.Id, i.InvestorId, i.Investor!.Name,
                i.FundId, i.Fund!.FundName,
                i.Amount, i.InvestmentDate, i.CurrentValue))
            .ToListAsync();

    public async Task<InvestmentDto?> GetByIdAsync(int id) =>
        await db.Investments
            .Include(i => i.Investor)
            .Include(i => i.Fund)
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new InvestmentDto(
                i.Id, i.InvestorId, i.Investor!.Name,
                i.FundId, i.Fund!.FundName,
                i.Amount, i.InvestmentDate, i.CurrentValue))
            .FirstOrDefaultAsync();

    public async Task<InvestmentDto> CreateAsync(CreateInvestmentDto dto)
    {
        var investorExists = await db.Investors.AnyAsync(i => i.Id == dto.InvestorId);
        var fundExists = await db.Funds.AnyAsync(f => f.Id == dto.FundId);

        if (!investorExists)
            throw new ArgumentException("Investor does not exist.");

        if (!fundExists)
            throw new ArgumentException("Fund does not exist.");

        var investment = new Investment
        {
            InvestorId = dto.InvestorId,
            FundId = dto.FundId,
            Amount = dto.Amount,
            InvestmentDate = dto.InvestmentDate,
            CurrentValue = dto.CurrentValue
        };

        db.Investments.Add(investment);
        await db.SaveChangesAsync();

        return (await GetByIdAsync(investment.Id))!;
    }
}
