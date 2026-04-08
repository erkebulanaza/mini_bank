using Application.Contracts.Interfaces;
using Application.DTOs.TransferDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    
    private readonly ITransactionServices _service;

    public TransactionsController(ITransactionServices service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransactionAsync([FromBody] CreateTransactionRequestDto dto)
    {
        return Ok(await _service.AddTransactionAsync(dto));
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllTransactionsAsync([FromBody] Guid userId)
    {
        return Ok(await _service.GetAllTransactionAsync(userId));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransactionByIdAsync(Guid id)
    {
        return Ok(await _service.GetTransactionByIdAsync(id));
    }
    
}