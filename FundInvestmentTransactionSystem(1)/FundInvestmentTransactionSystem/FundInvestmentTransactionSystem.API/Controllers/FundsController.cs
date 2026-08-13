using FundInvestmentTransactionSystem.API.DTOs;
using FundInvestmentTransactionSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FundInvestmentTransactionSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FundsController(IFundService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FundDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FundDto>> GetById(int id)
    {
        var fund = await service.GetByIdAsync(id);
        return fund is null ? NotFound(new { message = "Fund not found." }) : Ok(fund);
    }

    [HttpPost]
    public async Task<ActionResult<FundDto>> Create(CreateFundDto dto)
    {
        var fund = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = fund.Id }, fund);
    }
}
