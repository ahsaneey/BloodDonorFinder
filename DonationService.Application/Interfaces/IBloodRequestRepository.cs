using DonationService.Domain.Entities;

namespace DonationService.Application.Interfaces;

public interface IBloodRequestRepository
{
    Task<List<BloodRequest>> GetExpiredRequestsAsync(
        DateTime currentTime,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task AddAsync(
        BloodRequest bloodRequest,
        CancellationToken cancellationToken);

    Task<BloodRequest?> GetByIdAsync(
   Guid requestId,
   CancellationToken cancellationToken);
}