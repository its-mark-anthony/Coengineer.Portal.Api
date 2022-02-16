using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathDto : EntityBaseDto, IAuditableCreate
    {
        public ApprovalPathDto ApprovalPath { get; set; }

        public ModuleDto Module { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
