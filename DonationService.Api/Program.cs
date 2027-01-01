using DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;
using DonationService.Application.Features.BloodRequests.Queries.GetAllBloodRequests;
using FluentValidation;
using Serilog;
using DonationService.Application.Interfaces;
using DonationService.Infrastructure.Persistence;
using DonationService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Register PostgreSQL DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repository
builder.Services.AddScoped<IBloodRequestRepository, BloodRequestRepository>();
builder.Services.AddScoped<GetAllBloodRequestsHandler>();
builder.Services.AddScoped<CreateBloodRequestHandler>();
builder.Services.AddScoped<IValidator<CreateBloodRequestCommand>,CreateBloodRequestValidator>();

// Add services to the container.
builder.Services.AddControllers();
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