using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalPathItemStatus : DbEntityBase
    {
        public Guid ApprovalPathItemId { get; set; }

        public string SubStatus { get; set; }

        public virtual ApprovalPathItem ApprovalPathItem { get; set; }
    }
}
