namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteria : EntityBaseCriteria
    {
        public bool IncludeApprovalPathItems { get; set; }

        public bool IncludeUser { get; set; }

        public bool SortApprovalItems { get; set; }
    }
}
