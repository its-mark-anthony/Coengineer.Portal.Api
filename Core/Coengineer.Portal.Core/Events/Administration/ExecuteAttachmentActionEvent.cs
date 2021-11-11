using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class ExecuteAttachmentActionEvent : IntegrationEvent
    {
        public Guid? ExecutorUserId { get; set; }

        public JobSummaryDto JobDataSummary { get; set; }

        public IEnumerable<AttachmentActionRequestDto> Requests { get; set; }
    }
}
