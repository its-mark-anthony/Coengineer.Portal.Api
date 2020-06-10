using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserModuleApprovalPath : DbEntityBase
    {
        public Guid ApprovalPathId { get; set; }

        public Guid UserId { get; set; }

        public Guid ModuleId { get; set; }

        public virtual ApprovalPath ApprovalPath { get; set; }

        public virtual Module Module { get; set; }

        public virtual User User { get; set; }
    }
}
