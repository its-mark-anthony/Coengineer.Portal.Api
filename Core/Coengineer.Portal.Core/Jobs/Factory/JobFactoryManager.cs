using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class JobFactoryManager
    {
        private readonly IEventBus _eventBus;
        private readonly IDictionary<JobType, JobExecutorBase> _jobFactories;

        private JobFactoryManager(IEventBus eventBus)
        {
            _eventBus = eventBus;
            _jobFactories = new Dictionary<JobType, JobExecutorBase>()
            {
                { JobType.Unknown, new UnknownExecutor(_eventBus) },
                { JobType.Approval, new ApprovalHistoryExecutor(_eventBus) },
                { JobType.Attachment, new AttachmentExecutor(_eventBus) },
                { JobType.ReportAttachment, new ReportExecutor(_eventBus) }
            };
        }

        public static JobFactoryManager InitializeFactories(IEventBus eventBus) => new JobFactoryManager(eventBus);

        private JobExecutorBase GetJobFactory(JobType jobType, Guid? jobId = null)
        {
            var isObtained = _jobFactories.TryGetValue(jobType, out var jobProcess);
            if (!isObtained) throw new KeyNotFoundException();
            return jobId == null ? jobProcess : jobProcess.UpdateJobId((Guid)jobId);
        }

        public JobExecutorBase GetJobFactory(JobSummaryDto jobSummaryDto)
        {
            return GetJobFactory(jobSummaryDto?.JobType ?? JobType.Unknown, jobSummaryDto?.JobId);
        }
    }
}
