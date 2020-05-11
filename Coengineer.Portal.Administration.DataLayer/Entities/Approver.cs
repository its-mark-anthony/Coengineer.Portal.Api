using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Approver : DbEntityBase
    {
        public Guid UserId { get; set; }

        public virtual ApprovalPath ApprovalPath { get; set; }

        public virtual User User { get; set; }
    }
}
