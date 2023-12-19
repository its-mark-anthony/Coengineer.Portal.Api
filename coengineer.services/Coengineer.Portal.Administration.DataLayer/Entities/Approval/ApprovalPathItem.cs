using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalPathItem : DbEntityBase, IActivable
    {
        public Guid ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }

        public int ApprovalOrderNumber { get; set; }

        public bool IsActive { get; set; }

        public virtual Approver Approver { get; set; }

        public virtual ICollection<ApprovalPathItemStatus> ApprovalPathItemStatuses { get; set; }
    }
}
