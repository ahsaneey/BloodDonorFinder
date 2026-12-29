namespace DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;

public record CreateBloodRequestCommand(
    string PatientName,
    string BloodGroup,
    int UnitsRequired,
    string HospitalName,
    string HospitalAddress,
    decimal Latitude,
    decimal Longitude,
    DateTime RequiredDate,
    DateTime ExpiresAt,
    string UrgencyLevel
);