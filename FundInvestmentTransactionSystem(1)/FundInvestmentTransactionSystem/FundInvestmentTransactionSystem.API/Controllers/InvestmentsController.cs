using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FundInvestmentTransactionSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvestmentsController(IInvestmentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvestmentDto>>> GetAll()
        => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvestmentDto>> GetById(int id)
    {
        var investment = await service.GetByIdAsync(id);
        return investment is null
            ? NotFound(new { message = "Investment not found." })
            : Ok(investment);
    }

    [HttpPost]
    public async Task<ActionResult<InvestmentDto>> Create(CreateInvestmentDto dto)
    {
        try
        {
            var investment = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = investment.Id }, investment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
