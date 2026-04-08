using Domain.Entities;

namespace Application.Contracts.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction> GetTransactionByIdAsync(Guid id);
    Task<Transaction> AddTransactionAsync(Transaction transaction);
    Task<List<Transaction>> GetAllTransactionAsync(Guid userId);
}