using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class ExecuteApprovalActionEvent : IntegrationEvent
    {
        /// <summary>
        /// The approver user identification
        /// </summary>
        public Guid? ExecutorUserId { get; set; }

        public IEnumerable<ApprovalActionRequestDto> Requests { get; set; }

        public JobSummaryDto JobDataSummary { get; set; }
    }
}
