using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    [Obsolete("Use ExecuteApprovalActionEvent instead.")]
    public class CreateApprovalHistoryEvent : IntegrationEvent, IEventJob
    {
        public IEnumerable<ApprovalHistoryCreateDto> ApprovalHistoryCreates { get; set; }

        public Guid JobId { get; set; }

        public JobType JobType { get; set; }

        public object JobReferenceObject { get; set; }
    }
}
