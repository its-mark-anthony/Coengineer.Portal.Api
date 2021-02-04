using System;

namespace Coengineer.Portal.Models
{
    public interface IApprovable
    {
        Guid? ProcessedById { get; set; }

        string ProcessedBy { get; set; }

        Guid? NextApproverId { get; set; }

        string NextApprover { get; set; }
    }
}
