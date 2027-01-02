using DonationService.Application.Interfaces;
using DonationService.Application.Exceptions;
using DonationService.Domain.Enums;

namespace DonationService.Application.Features.BloodRequests.Commands.ApproveBloodRequest;

public class ApproveBloodRequestHandler
{
    private readonly IBloodRequestRepository _repository;

    public ApproveBloodRequestHandler(
        IBloodRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        ApproveBloodRequestCommand command,
        CancellationToken cancellationToken)
    {
        var request = await _repository.GetByIdAsync(
            command.RequestId,
            cancellationToken);

        if (request is null)
        {
            throw new NotFoundException(
                "Blood request not found.");
        }

        if (request.Status != RequestStatus.Pending)
        {
            throw new ConflictException(
                "Only pending requests can be approved.");
        }

        if (request.ExpiresAt <= DateTime.UtcNow)
        {
            throw new ConflictException(
                "Cannot approve a request past its expiry date.");
        }

        request.Approve();

        await _repository.SaveChangesAsync(cancellationToken);
    }
}