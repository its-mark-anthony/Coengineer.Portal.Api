using System;
using System.Collections.Generic;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.JobCore
{
    public class JobFactoryManager<TData>
    {
        private readonly IEventBus _eventBus;
        private readonly IDictionary<JobType, IJobProcess<TData>> _jobFactories;

        private JobFactoryManager(IEventBus eventBus)
        {
            _eventBus = eventBus;
            _jobFactories = new Dictionary<JobType, IJobProcess<TData>>()
            {
                { JobType.ApproveTimesheet, new ApproveTimesheetJob<TData>(_eventBus) },
                { JobType.SubmitTimesheet, new SubmitTimesheetJob<TData>(_eventBus) },
                { JobType.ReOpenTimesheet, new ReopenTimesheetJob<TData>(_eventBus) },
                { JobType.RejectTimesheet, new RejectTimesheetJob<TData>(_eventBus) }
            };
        }

        public static JobFactoryManager<TData> InitializeFactories(IEventBus eventBus) => new JobFactoryManager<TData>(eventBus);

        public IJobProcess<TData> GetJobFactory(JobType jobType, Guid? jobId = null)
        {
            var isObtained = _jobFactories.TryGetValue(jobType, out var jobProcess);
            if (!isObtained) throw new KeyNotFoundException();
            return jobId == null ? jobProcess : jobProcess.UpdateJobId((Guid)jobId);
        }
    }
}
