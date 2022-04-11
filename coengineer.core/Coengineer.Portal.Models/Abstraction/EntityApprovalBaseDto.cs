using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public abstract class EntityApprovalBaseDto : EntityBaseDto
    {
        public ApprovalStatus ApprovalStatus { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
