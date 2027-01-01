using DonationService.Domain.Entities;

namespace DonationService.Application.Interfaces;

public interface IBloodRequestReadRepository
{
    Task<List<BloodRequest>> GetAllAsync(
        CancellationToken cancellationToken);
}