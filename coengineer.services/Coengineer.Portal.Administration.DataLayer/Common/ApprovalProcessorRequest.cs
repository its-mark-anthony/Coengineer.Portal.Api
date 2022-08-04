using Coengineer.Portal.Shared;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalProcessorRequest
    {
        public ApprovalHistory ApprovalHistory { get; set; }

        public bool TargetForCreation { get; set; }

        public Guid? UserApproverId { get; set; }

        public Guid EntityReferenceId { get; set; }

        public bool IsEntityModuleApprovalPath =>
            CommonUtility
                .GetEntityModuleApprovalPathTypes()
                .Contains(ApprovalHistory.ModuleCode);
    }
}
