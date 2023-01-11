using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemsCriteriaDto : BaseFilterCriteria
    {
        public Guid? ApprovalPathId { get; set; }

        public Guid? ApproverId { get; set; }
    }
}
