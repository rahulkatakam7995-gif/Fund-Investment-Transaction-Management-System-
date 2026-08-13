using FundInvestmentTransactionSystem.API.Data;
using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using FundInvestmentTransactionSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FundInvestmentTransactionSystem.API.Services;

public class InvestorService(ApplicationDbContext db) : IInvestorService
{
    public async Task<IEnumerable<InvestorDto>> GetAllAsync() =>
        await db.Investors.AsNoTracking()
            .OrderBy(i => i.Id)
            .Select(i => new InvestorDto(i.Id, i.Name, i.Email, i.Phone))
            .ToListAsync();

    public async Task<InvestorDto?> GetByIdAsync(int id) =>
        await db.Investors.AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new InvestorDto(i.Id, i.Name, i.Email, i.Phone))
            .FirstOrDefaultAsync();

    public async Task<InvestorDto> CreateAsync(CreateInvestorDto dto)
    {
        var investor = new Investor
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone
        };

        db.Investors.Add(investor);
        await db.SaveChangesAsync();

        return new InvestorDto(investor.Id, investor.Name, investor.Email, investor.Phone);
    }
}
