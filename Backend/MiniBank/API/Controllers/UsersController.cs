using Application.Contracts.Interfaces;
using Application.DTOs.UserDTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserServices _service;

    public UsersController(IUserServices service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsersAsync()
    {
        var users = await _service.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequestDto user)
    {
        return Ok(await _service.RegisterAsync(user));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateUserAsync([FromBody] UpdateUserRequestDto user)
    {
        return Ok(await _service.UpdateUserAsync(user));
    }

    [HttpPut("{id}/Unblocked")]
    public async Task<IActionResult> UnblockedUserAsync(Guid id)
    {
        return Ok(await _service.UnblockedUserByIdAsync(id));
    }

    [HttpPut("{id}/Blocked")]
    public async Task<IActionResult> BlockedUserAsync(Guid id)
    {
        return Ok(await _service.BlockedUserByIdAsync(id));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserByIdAsync(Guid id)
    {
        return Ok(await _service.GetUserByIdAsync(id));
    }
}