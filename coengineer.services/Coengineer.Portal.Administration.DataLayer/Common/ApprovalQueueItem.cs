using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalQueueItem
    {
        public string UserFullName { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public ApprovalProcessor ApprovalProcessor { get; set; }

        public bool HasApprovalPath { get; set; }
    }
}
