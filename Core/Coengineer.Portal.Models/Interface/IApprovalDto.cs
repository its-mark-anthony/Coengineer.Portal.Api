using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public interface IApprovalDto
    {
        string UserFullName { get; set; }

        decimal TimeoffDuration { get; set; }

        PendingApproverType PendingApprover { get; set; }

        decimal TotalWorkHours { get; }
    }
}
