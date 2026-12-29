using DonationService.Application.Interfaces;
using DonationService.Domain.Entities;

namespace DonationService.Application.Features.BloodRequests.Queries.GetAllBloodRequests;

public class GetAllBloodRequestsHandler
{
    private readonly IBloodRequestRepository _repository;

    public GetAllBloodRequestsHandler(
        IBloodRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<BloodRequest>> Handle(
        GetAllBloodRequestsQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}