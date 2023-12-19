using Coengineer.Portal.Core;
using NodaTime;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalHistoryStatus : DbEntityIdBase
    {
        public Guid ApprovalHistoryId { get; set; }

        public string SubStatus { get; set; }

        public string Comment { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant CreatedOn { get; set; }

        public virtual ApprovalHistory ApprovalHistory { get; set; }
    }
}
