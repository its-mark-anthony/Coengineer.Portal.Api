using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueDto : EntityApprovalBaseDto
    {
        public string UserFullName { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public dynamic EntityObject { get; set; }
    }
}
