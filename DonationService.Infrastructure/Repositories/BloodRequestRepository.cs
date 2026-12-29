using DonationService.Application.Interfaces;
using DonationService.Domain.Entities;
using DonationService.Domain.Enums;
using DonationService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DonationService.Infrastructure.Repositories;

public class BloodRequestRepository : IBloodRequestRepository
{
    private readonly ApplicationDbContext _context;

    public BloodRequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<BloodRequest>> GetExpiredRequestsAsync(
        DateTime currentTime,
        CancellationToken cancellationToken)
    {
        return await _context.BloodRequests
            .Where(request =>
                request.Status == RequestStatus.Active &&
                request.ExpiresAt <= currentTime)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task<List<BloodRequest>> GetAllAsync(
    CancellationToken cancellationToken)
    {
        return await _context.BloodRequests
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(
    BloodRequest bloodRequest,
    CancellationToken cancellationToken)
    {
        await _context.BloodRequests.AddAsync(
            bloodRequest,
            cancellationToken);
    }
}