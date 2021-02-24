using System;
using Coengineer.Portal.EventBus;

namespace Coengineer.Portal.Core
{
    public class UpdateApproverEvent : IntegrationEvent
    {
        public Guid UserId { get; set; }
    }
}
