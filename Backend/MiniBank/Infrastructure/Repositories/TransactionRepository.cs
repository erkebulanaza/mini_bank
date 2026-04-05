using Application.Contracts.Interfaces;
using Domain.Entities;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _repo;
    public TransactionRepository(AppDbContext repo)
    {
        _repo = repo;
    }


    public async Task<Transaction> GetTransactionByIdAsync(Guid id)
    {
        return await _repo.Transactions.FindAsync(id) ?? throw new InvalidOperationException();
    }

    public async Task<Transaction> AddTransactionAsync(Transaction transaction)
    {
        await _repo.AddAsync(transaction);
        var sender = await _repo.Users.FindAsync(transaction.SenderAccountId);
        var receiver = await _repo.Users.FindAsync(transaction.ReceiverAccountId);
        if (sender.Balance < transaction.Amount || sender.IsBlocked || receiver.IsBlocked)
        {
            throw new InvalidOperationException();
        }
        sender.Balance -= transaction.Amount;
        receiver.Balance += transaction.Amount;
        await _repo.SaveChangesAsync();
        return transaction;
    }

    public async Task<List<Transaction>> GetAllTransactionAsync()
    {
        return await _repo.Transactions.ToListAsync();
    }
}