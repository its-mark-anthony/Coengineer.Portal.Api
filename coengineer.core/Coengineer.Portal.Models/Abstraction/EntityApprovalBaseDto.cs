using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public abstract class EntityApprovalBaseDto : EntityBaseDto
    {
        public bool HasApprovalPath { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
