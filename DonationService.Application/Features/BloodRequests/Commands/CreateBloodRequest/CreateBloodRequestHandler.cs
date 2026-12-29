using DonationService.Application.Interfaces;
using DonationService.Domain.Entities;

namespace DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;

public class CreateBloodRequestHandler
{
    private readonly IBloodRequestRepository _repository;

    public CreateBloodRequestHandler(
        IBloodRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateBloodRequestCommand command,
        Guid requesterUserId,
        CancellationToken cancellationToken)
    {
        var bloodRequest = new BloodRequest
        {
            RequestId = Guid.NewGuid(),
            RequesterUserId=requesterUserId,
            PatientName = command.PatientName,
            BloodGroup = command.BloodGroup,
            UnitsRequired = command.UnitsRequired,
            HospitalName = command.HospitalName,
            HospitalAddress = command.HospitalAddress,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            RequiredDate = command.RequiredDate,
            ExpiresAt = command.ExpiresAt,
            UrgencyLevel = command.UrgencyLevel,
            Status = DonationService.Domain.Enums.RequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(bloodRequest, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        return bloodRequest.RequestId;
    }
}