using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserModuleApprovalPath : DbEntityBase
    {
        public Guid ApprovalPathId { get; set; }

        public Guid UserId { get; set; }

        public EntityType ModuleCode { get; set; }

        public virtual ApprovalPath ApprovalPath { get; set; }

        public virtual User User { get; set; }
    }
}
