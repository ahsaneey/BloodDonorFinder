using DonationService.Api.Common.Responses;
using DonationService.Api.Middleware;
using DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;
using DonationService.Application.Features.BloodRequests.Queries.GetAllBloodRequests;
using DonationService.Application.Features.BloodRequests.Commands.ApproveBloodRequest;
using DonationService.Application.Interfaces;
using DonationService.Infrastructure.Persistence;
using DonationService.Infrastructure.Repositories;
using DonationService.Api.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddLoggingConfiguration();

// Register PostgreSQL DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repository
builder.Services.AddScoped<IBloodRequestRepository, BloodRequestRepository>();
builder.Services.AddScoped<IBloodRequestReadRepository,BloodRequestReadRepository>();

builder.Services.AddScoped<GetAllBloodRequestsHandler>();
builder.Services.AddScoped<CreateBloodRequestHandler>();
builder.Services.AddScoped<ApproveBloodRequestHandler>();


builder.Services.AddScoped<IValidator<CreateBloodRequestCommand>,CreateBloodRequestValidator>();

// Add services to the container.
builder.Services.AddApiConfiguration();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSerilogRequestLogging();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStandardStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();