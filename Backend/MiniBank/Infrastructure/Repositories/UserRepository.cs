using Application.Contracts.Interfaces;
using Domain.Entities;
using Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User> RegisterAsync(User user, string password)
    {

        var hasher = new PasswordHasher<User>();
        
        user.HashPassword(hasher.HashPassword(user, password));
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
        return user;
    }

    public async Task<User> LoginAsync(string email, string password)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u =>
            u.Email == email);
        if (user == null)
        {
            throw  new InvalidOperationException();
        }
        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.Password, password);

        if (result == PasswordVerificationResult.Success)
        {
            return user;
        }
        return null;

    }

    public async Task<User> GetUserByIdAsync(Guid id)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id) ?? throw new InvalidOperationException();
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        var updatedUser = await _dbContext.Users.FindAsync(user.Id) ?? throw new InvalidOperationException();
        var  hasher = new PasswordHasher<User>();
        
        updatedUser.UpdateUser(user.Name, user.Email, hasher.HashPassword(user, updatedUser.Password));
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
        return blockedUser ?? throw new InvalidOperationException();
    }

    public async Task<User> UnblockedUserByIdAsync(Guid id)
    {
        var unblockedUser = await _dbContext.Users.FindAsync(id);
        if (unblockedUser != null)
        {
            unblockedUser.UnblockUser();
        }
        await _dbContext.SaveChangesAsync();
        return unblockedUser ?? throw new InvalidOperationException();
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _dbContext.Users.ToListAsync();
    }
}