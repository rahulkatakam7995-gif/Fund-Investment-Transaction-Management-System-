using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FundInvestmentTransactionSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController(ITransactionService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAll()
        => Ok(await service.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<TransactionDto>> Create(CreateTransactionDto dto)
    {
        try
        {
            var transaction = await service.CreateAsync(dto);
            return Ok(transaction);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
