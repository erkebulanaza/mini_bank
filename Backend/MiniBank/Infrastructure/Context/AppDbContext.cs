using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Context;

public class AppDbContext : DbContext
{
    
    public AppDbContext(DbContextOptions options) : base(options)
    {}

    public DbSet<User> Users { get; set; } = null;
    public DbSet<Transaction> Transactions { get; set; } = null;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>();
        modelBuilder.Entity<Transaction>();
    }
}