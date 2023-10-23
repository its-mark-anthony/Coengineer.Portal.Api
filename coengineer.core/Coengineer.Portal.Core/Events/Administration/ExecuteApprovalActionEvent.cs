using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class ExecuteApprovalActionEvent : IntegrationEvent
    {
        public string ExecutorEmail { get; set; }

        public Guid CompanyId { get; set; }

        public JobSummaryDto JobDataSummary { get; set; }

        public IEnumerable<ApprovalActionRequestDto> Requests { get; set; }
    }
}
