using Application.DTOs.TransferDTOs;

namespace Application.Contracts.Interfaces;

public interface ITransactionServices
{
    Task<TransactionResponseDto> GetTransactionByIdAsync(Guid id);
    Task<TransactionResponseDto> AddTransactionAsync(CreateTransactionRequestDto transaction);
    Task<List<TransactionResponseDto>> GetAllTransactionAsync(Guid userId);
}