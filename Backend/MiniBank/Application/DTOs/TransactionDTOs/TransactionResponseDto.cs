namespace Application.DTOs.TransferDTOs;

public class TransactionResponseDto
{
    public Guid Id { get; set; }
    public Guid SenderAccountId { get; set; }
    public Guid ReceiverAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Type { get; set; }
}