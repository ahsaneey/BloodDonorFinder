using Dapper;
using DonationService.Application.Interfaces;
using DonationService.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace DonationService.Infrastructure.Repositories;

public class BloodRequestReadRepository : IBloodRequestReadRepository
{
    private readonly string _connectionString;

    public BloodRequestReadRepository(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string not found.");
    }

    public async Task<List<BloodRequest>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        await using var connection =
            new NpgsqlConnection(_connectionString);

        const string sql = """
            SELECT * FROM "BloodRequests"
            """;

        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            cancellationToken: cancellationToken);

        var requests = await connection
            .QueryAsync<BloodRequest>(command);

        return requests.ToList();
    }
}