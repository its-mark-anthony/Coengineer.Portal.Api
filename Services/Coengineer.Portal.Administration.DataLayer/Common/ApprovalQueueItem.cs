using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalQueueItem
    {
        public string UserFullName { get; set; }

        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public ApprovalProcessor ApprovalProcessor { get; set; }
    }
}
