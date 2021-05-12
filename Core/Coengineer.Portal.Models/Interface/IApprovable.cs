using System;

namespace Coengineer.Portal.Models
{
    public interface IApprovable
    {
        Guid? ProcessedByUserId { get; set; }

        string ProcessedBy { get; set; }

        Guid? NextApproverUserId { get; set; }

        string NextApprover { get; set; }
    }
}
