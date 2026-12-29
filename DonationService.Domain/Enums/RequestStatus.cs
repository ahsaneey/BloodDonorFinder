using System;
using System.Collections.Generic;
using System.Text;


namespace DonationService.Domain.Enums;

public enum RequestStatus
{
    Pending,
    Active,
    Rejected,
    Fulfilled,
    Cancelled,
    Expired
}

