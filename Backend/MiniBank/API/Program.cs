using Application.Contracts.Interfaces;
using Application.Services;
using Infrastructure.Context;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IUserRepository, UserRepository>(); 
builder.Services.AddScoped<IUserServices, UserServices>(); 
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>(); 
builder.Services.AddScoped<ITransactionServices, TransactionServices>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Infrastructure")));

var app = builder.Build();

app.MapControllers();

app.UseHttpsRedirection();
app.Run();