using Application.Contracts.Interfaces;
using Application.DTOs.TransferDTOs;
using Domain.Entities;

namespace Application.Services;

public class TransactionServices : ITransactionServices
{
    private readonly ITransactionRepository _transaction;
    public TransactionServices(ITransactionRepository transaction)
    {
        _transaction = transaction;
    }

    public async Task<TransactionResponseDto> GetTransactionByIdAsync(Guid id)
    {
        var transaction = await _transaction.GetTransactionByIdAsync(id);
        return new TransactionResponseDto
        {
            Id = transaction.Id,
            SenderAccountId = transaction.SenderAccountId,
            ReceiverAccountId = transaction.ReceiverAccountId,
            Amount = transaction.Amount,
            CreatedAt = transaction.CreatedAt,
            Type = transaction.Type,
        };
    }

    public async Task<TransactionResponseDto> AddTransactionAsync(CreateTransactionRequestDto transaction)
    {
        var newTransaction = new Transaction(transaction.SenderAccountId, transaction.ReceiverAccountId,  transaction.Amount);
        await _transaction.AddTransactionAsync(newTransaction);
        return new TransactionResponseDto
        {
            Id = newTransaction.Id,
            SenderAccountId = newTransaction.SenderAccountId,
            ReceiverAccountId = newTransaction.ReceiverAccountId,
            Amount = newTransaction.Amount,
            CreatedAt = newTransaction.CreatedAt,
            Type = newTransaction.Type
        };
    }

    public async Task<List<TransactionResponseDto>> GetAllTransactionAsync(Guid userId)
    {
        var transactions = await _transaction.GetAllTransactionAsync(userId);
        return transactions.Select(transaction => new TransactionResponseDto
        {
            Id = transaction.Id,
            SenderAccountId = transaction.SenderAccountId,
            ReceiverAccountId = transaction.ReceiverAccountId,
            Amount = transaction.Amount,
            CreatedAt = transaction.CreatedAt,
            Type = transaction.Type
        }).ToList();
    }
}