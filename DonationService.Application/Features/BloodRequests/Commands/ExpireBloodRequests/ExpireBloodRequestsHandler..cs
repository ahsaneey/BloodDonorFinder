using DonationService.Application.Interfaces;
using DonationService.Domain.Enums;

namespace DonationService.Application.Features.BloodRequests.Commands.ExpireBloodRequests;

public class ExpireBloodRequestsHandler
{
    private readonly IBloodRequestRepository _repository;

    public ExpireBloodRequestsHandler(
        IBloodRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        ExpireBloodRequestsCommand command,
        CancellationToken cancellationToken)
    {
        var expiredRequests = await _repository.GetExpiredRequestsAsync(
            DateTime.UtcNow,
            cancellationToken);

        foreach (var request in expiredRequests)
        {
            request.Expire();
        }

        if (expiredRequests.Count > 0)
        {
            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}
