using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.Authorization;
using Application.Contracts.Interfaces;
using Application.DTOs.UserDTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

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
    [Authorize(Roles = "Admin")]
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
    [Authorize]
    public async Task<IActionResult> UpdateUserAsync([FromBody] UpdateUserRequestDto user)
    {
        return Ok(await _service.UpdateUserAsync(user));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/Unblocked")]
    public async Task<IActionResult> UnblockedUserAsync(Guid id)
    {
        return Ok(await _service.UnblockedUserByIdAsync(id));
    }

    [Authorize(Roles = "Admin")]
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

    [HttpPost("login")]
    public async Task<IActionResult> LoginUserAsync(LoginUserDto dto)
    {
        UserResponseDto findUser = await _service.LoginAsync(dto.Email, dto.Password);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, findUser.Email),
            new(ClaimTypes.Role, findUser.Role),
        };

        var jwt = new JwtSecurityToken(
            issuer: AuthOptions.ISSUER,
            audience: AuthOptions.AUDIENCE,
            claims: claims,
            expires: DateTime.UtcNow.Add(TimeSpan.FromHours(1)),
            signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(),
                SecurityAlgorithms.HmacSha256)
        );
        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(jwt),
            dto = findUser
        });
    }
}