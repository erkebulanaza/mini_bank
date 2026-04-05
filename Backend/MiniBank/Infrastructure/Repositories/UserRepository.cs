using Application.Contracts.Interfaces;
using Domain.Entities;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User> RegisterAsync(User user)
    {
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
        return user;
    }

    public async Task<User> LoginAsync(string username, string password)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Name.ToLower() == username.ToLower() && u.Password == password) ?? throw new InvalidOperationException();
        
    }

    public async Task<User> GetUserByIdAsync(Guid id)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id) ?? throw new InvalidOperationException();
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        var updatedUser = await _dbContext.Users.FindAsync(user.Id) ?? throw new InvalidOperationException();
        updatedUser.UpdateUser(user.Name, user.Email, user.Password);
        await _dbContext.SaveChangesAsync();
        return updatedUser;
    }

    public async Task<User> BlockedUserByIdAsync(Guid id)
    {
        var blockedUser = await _dbContext.Users.FindAsync(id);
        if (blockedUser != null)
        {
            blockedUser.BlockUser();
        }

        await _dbContext.SaveChangesAsync();
        return blockedUser;
    }

    public async Task<User> UnblockedUserByIdAsync(Guid id)
    {
        var unblockedUser = await _dbContext.Users.FindAsync(id);
        if (unblockedUser != null)
        {
            unblockedUser.UnblockUser();
        }
        await _dbContext.SaveChangesAsync();
        return unblockedUser;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _dbContext.Users.ToListAsync();
    }
}