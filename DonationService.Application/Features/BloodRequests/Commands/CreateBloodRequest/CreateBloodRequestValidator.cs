using FluentValidation;

namespace DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;

public class CreateBloodRequestValidator
    : AbstractValidator<CreateBloodRequestCommand>
{
    public CreateBloodRequestValidator()
    {
        RuleFor(x => x.PatientName)
            .NotEmpty()
            .WithMessage("Patient name is required.");

        RuleFor(x => x.UnitsRequired)
           .GreaterThan(0)
           .WithMessage("Units required must be greater than zero.");

        RuleFor(x => x.BloodGroup)
           .Must(group => new[]
            {
             "A+", "A-", "B+", "B-",
              "AB+", "AB-", "O+", "O-"
            }.Contains(group))
            .WithMessage("Invalid blood group.");

        RuleFor(x => x.HospitalName)
          .NotEmpty()
          .WithMessage("Hospital name is required.");


        RuleFor(x => x.HospitalAddress)
          .NotEmpty()
          .WithMessage("Hospital address is required.");

        RuleFor(x => x.Latitude)
          .InclusiveBetween(-90, 90)
          .WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
         .InclusiveBetween(-180, 180)
         .WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.RequiredDate)
         .NotEmpty()
         .WithMessage("Required date is required.");

        RuleFor(x => x.ExpiresAt)
          .GreaterThan(x => x.RequiredDate)
          .WithMessage("Expiry date must be after the required date.");


        RuleFor(x => x.UrgencyLevel)
          .Must(level => new[]
          {
             "Normal", "Urgent", "Emergency"
          }.Contains(level))
         .WithMessage("Invalid urgency level.");

    }
}