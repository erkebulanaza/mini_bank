using Application.Contracts.Interfaces;
using Application.DTOs.UserDTOs;
using Domain.Entities;

namespace Application.Services;

public class UserServices : IUserServices
{
    private readonly IUserRepository _repository;

    public UserServices(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserResponseDto> RegisterAsync(CreateUserRequestDto user)
    {
        var newUser = new User(user.Name, user.Email, user.Password);
        
        await _repository.RegisterAsync(newUser,  user.Password);
        return new UserResponseDto
        {
            Id = newUser.Id,
            Name = newUser.Name,
            Email = newUser.Email,
            Password = newUser.Password,
            IsBlocked = newUser.IsBlocked,
            Balance = newUser.Balance
        };
    }

    public async Task<UserResponseDto> LoginAsync(string email, string password)
    {
        var user = await _repository.LoginAsync(email, password);

        return new UserResponseDto()
        {
            Id =  user.Id,
            Email = user.Email,
            Password = user.Password,
            Role = user.Role
        };
    }

    public async Task<UserResponseDto> GetUserByIdAsync(Guid id)
    {
        var user = await _repository.GetUserByIdAsync(id);
        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Password = user.Password,
            IsBlocked = user.IsBlocked,
            Balance = user.Balance
        };
    }

    public async Task<UserResponseDto> UpdateUserAsync(UpdateUserRequestDto user)
    {
        var userToUpdate = await _repository.GetUserByIdAsync(user.Id);
        userToUpdate.UpdateUser(user.Name, user.Email, user.Password);
        await _repository.UpdateUserAsync(userToUpdate);
        return new UserResponseDto
        {
            Id = userToUpdate.Id,
            Name = userToUpdate.Name,
            Email = userToUpdate.Email,
            Password = userToUpdate.Password,
            IsBlocked = userToUpdate.IsBlocked,
            Balance = userToUpdate.Balance
        };
    }

    public async Task<bool> BlockedUserByIdAsync(Guid id)
    {
        await _repository.BlockedUserByIdAsync(id);
        return true;
    }

    public async Task<bool> UnblockedUserByIdAsync(Guid id)
    {
        await _repository.UnblockedUserByIdAsync(id);
        return true;
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _repository.GetAllUsersAsync();
        return users.Select(user => new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Password = user.Password,
            IsBlocked = user.IsBlocked,
            Balance = user.Balance
        }).ToList();
    }
}