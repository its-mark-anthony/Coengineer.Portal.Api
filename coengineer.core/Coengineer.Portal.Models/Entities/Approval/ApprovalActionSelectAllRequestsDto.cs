using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionSelectAllRequestsDto : JobReferenceDto
    {
        // Under same Approval Path but waiting on another user
        public bool Others { get; set; }

        // Not on the same Approval Path
        public bool IncludeOthersApproval { get; set; }

        // Target Entity type data is the approval
        public EntityType TargetEntityType { get; set; }

        // Under which Entity Type is the approval
        public EntityType EntityType { get; set; }


        public ApprovalAction Action { get; set; }
        public string Comment { get; set; }
    }
}
