using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class SaveAttachmentEvent : IntegrationEvent
    {
        public Guid? ExecutorUserId { get; set; }

        public Guid CompanyId { get; set; }

        public JobSummaryDto JobDataSummary { get; set; }

        public IEnumerable<AttachmentUploadDto> Requests { get; set; }
    }
}
