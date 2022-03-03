using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalStatusItem
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ApprovalStatus Status { get; set; }

        public ApprovalProcessor ApprovalProcessor { get; set; }
    }
}
