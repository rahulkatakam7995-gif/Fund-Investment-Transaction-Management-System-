using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FundInvestmentTransactionSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvestorsController(IInvestorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvestorDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvestorDto>> GetById(int id)
    {
        var investor = await service.GetByIdAsync(id);
        return investor is null ? NotFound(new { message = "Investor not found." }) : Ok(investor);
    }

    [HttpPost]
    public async Task<ActionResult<InvestorDto>> Create(CreateInvestorDto dto)
    {
        var investor = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = investor.Id }, investor);
    }
}
