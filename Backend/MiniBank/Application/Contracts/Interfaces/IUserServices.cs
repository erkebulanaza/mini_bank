using Application.DTOs.UserDTOs;

namespace Application.Contracts.Interfaces;

public interface IUserServices
{
    Task<UserResponseDto> RegisterAsync(CreateUserRequestDto user);
    Task<UserResponseDto> LoginAsync(string username, string password);
    Task<UserResponseDto> GetUserByIdAsync(Guid id);
    Task<UserResponseDto> UpdateUserAsync(UpdateUserRequestDto user);
    Task<bool> BlockedUserByIdAsync(Guid id);
    Task<bool> UnblockedUserByIdAsync(Guid id);
    Task<List<UserResponseDto>> GetAllUsersAsync();
}