using Domain.Entities;

namespace Application.Contracts.Interfaces;

public interface IUserRepository
{
    Task<User> RegisterAsync(User user);
    Task<User> LoginAsync(string username, string password);
    Task<User> GetUserByIdAsync(Guid id);
    Task<User> UpdateUserAsync(User user);
    Task<User> BlockedUserByIdAsync(Guid id);
    Task<User> UnblockedUserByIdAsync(Guid id);
    Task<List<User>> GetAllUsersAsync();
}