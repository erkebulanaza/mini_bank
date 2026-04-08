namespace Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public bool IsBlocked { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public decimal Balance { get; private set; }
    public string Role { get; private set; }


    public User(string name, string email, string password)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        Password = password;
        IsBlocked = false;
        CreatedAt = DateTime.UtcNow;
        Balance= 0;
        Role = "User";
    }

    public void UpdateUser(string name, string email, string password)
    {
        Name = name;
        Email = email;
        Password = password;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void BlockUser()
    {
        IsBlocked = true;
    }
    
    public void UnblockUser()
    {
        IsBlocked = false;
    }

    public void HashPassword(string password)
    {
        Password = password;
    }
    
    public void BalanceUpdate(decimal amount)
    {
        Balance += amount;
    }
}