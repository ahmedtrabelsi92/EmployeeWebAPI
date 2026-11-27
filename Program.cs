using Microsoft.EntityFrameworkCore;
using EmployeeWebAPI.Data; // Assurez-vous que le namespace correspond au dossier de votre DbContext

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. Enregistrement du contexte EF Core avec SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();