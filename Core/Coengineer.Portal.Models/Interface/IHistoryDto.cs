using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public interface IHistoryDto
    {
        Guid? ApproverId { get; set; }

        Instant ApprovedOn { get; set; }

        ApprovalStatus Status { get; set; }
    }
}
