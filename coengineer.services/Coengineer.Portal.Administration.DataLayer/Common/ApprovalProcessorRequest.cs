using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalProcessorRequest
    {
        public ApprovalHistory ApprovalHistory { get; set; }

        public Guid? UserApproverId { get; set; }

        public Guid EntityReferenceId { get; set; }
    }
}
