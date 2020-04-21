using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.User.DataLayer
{
    public class Approver : DbEntityBase
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public virtual IEnumerable<ApprovalPath> ApprovalPaths { get; set; }

        public virtual IEnumerable<ApprovalMapping> ApprovalMappings { get; set; }
    }
}
