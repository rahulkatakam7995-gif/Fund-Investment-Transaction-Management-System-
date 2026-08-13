using FundInvestmentTransactionSystem.API.Data;
using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using FundInvestmentTransactionSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FundInvestmentTransactionSystem.API.Services;

public class TransactionService(ApplicationDbContext db) : ITransactionService
{
    private static readonly string[] AllowedTypes = { "Buy", "Sell", "Deposit", "Withdrawal" };

    public async Task<IEnumerable<TransactionDto>> GetAllAsync() =>
        await db.Transactions
            .Include(t => t.Investment)!.ThenInclude(i => i!.Fund)
            .Include(t => t.Investment)!.ThenInclude(i => i!.Investor)
            .AsNoTracking()
            .OrderByDescending(t => t.TransactionDate)
            .Select(t => new TransactionDto(
                t.Id,
                t.InvestmentId,
                t.Investment!.Fund!.FundName,
                t.Investment!.Investor!.Name,
                t.TransactionType,
                t.Amount,
                t.TransactionDate,
                t.Description))
            .ToListAsync();

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto)
    {
        if (!AllowedTypes.Contains(dto.TransactionType))
            throw new ArgumentException("Transaction type must be Buy, Sell, Deposit, or Withdrawal.");

        var investment = await db.Investments
            .Include(i => i.Fund)
            .Include(i => i.Investor)
            .FirstOrDefaultAsync(i => i.Id == dto.InvestmentId);

        if (investment is null)
            throw new ArgumentException("Investment does not exist.");

        var transaction = new Transaction
        {
            InvestmentId = dto.InvestmentId,
            TransactionType = dto.TransactionType,
            Amount = dto.Amount,
            TransactionDate = dto.TransactionDate,
            Description = dto.Description
        };

        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();

        return new TransactionDto(
            transaction.Id,
            investment.Id,
            investment.Fund!.FundName,
            investment.Investor!.Name,
            transaction.TransactionType,
            transaction.Amount,
            transaction.TransactionDate,
            transaction.Description);
    }
}
