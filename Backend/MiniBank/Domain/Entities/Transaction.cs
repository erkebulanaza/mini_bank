using System.Transactions;

namespace Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid SenderAccountId { get; private set; }
    public Guid ReceiverAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string Type { get; private set; }

    public Transaction(Guid senderAccountId, Guid receiverAccountId, decimal amount, string type = "")
    {
        Id = Guid.NewGuid();
        SenderAccountId = senderAccountId;
        ReceiverAccountId = receiverAccountId;
        Amount = amount;
        Type = type;
        CreatedAt = DateTime.UtcNow;
    }
}