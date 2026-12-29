using System;
using System.Collections.Generic;
using System.Text;
using DonationService.Domain.Enums;


namespace DonationService.Domain.Entities;

public class BloodRequest
{
    public Guid RequestId { get; set; }

    public Guid RequesterUserId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string BloodGroup { get; set; } = string.Empty;

    public int UnitsRequired { get; set; }

    public string HospitalName { get; set; } = string.Empty;

    public string HospitalAddress { get; set; } = string.Empty;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public DateTime RequiredDate { get; set; }

    public DateTime ExpiresAt { get; set; }

    public string UrgencyLevel { get; set; } = string.Empty;

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }



    public void Approve()
    {
        if(Status!= RequestStatus.Pending)
        {
            throw new InvalidOperationException("Only pending requests can be Approved");
        }
        Status = RequestStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Reject()
    {
        if (Status != RequestStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending requests can be rejected.");
        }

        Status = RequestStatus.Rejected;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Fulfill()
    {
        if (Status != RequestStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active requests can be fulfilled.");
        }

        Status = RequestStatus.Fulfilled;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Cancel()
    {
        if (Status != RequestStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active requests can be cancelled.");
        }

        Status = RequestStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Expire()
    {
        if (Status != RequestStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active requests can be expired.");
        }

        Status = RequestStatus.Expired;
        UpdatedAt = DateTime.UtcNow;
    }
}



