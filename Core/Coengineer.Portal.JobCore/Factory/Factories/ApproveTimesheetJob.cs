using System;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.JobCore
{
    internal class ApproveTimesheetJob<TData> : IJobProcess<TData>
    {
        private readonly JobSaveDto _jobDetails;
        private readonly IEventBus _eventBus;

        public ApproveTimesheetJob(IEventBus eventBus)
        {
            _eventBus = eventBus;
            _jobDetails = new JobSaveDto()
            {
                Id = Guid.NewGuid(),
                Type = JobType.ApproveTimesheet,
                Title = "Approve Timesheet Process"
            };
        }

        public JobSaveDto GetJobInfo()
        {
            return _jobDetails;
        }

        public IJobProcess<TData> UpdateJobId(Guid jobId)
        {
            _jobDetails.Id = jobId;
            return this;
        }

        public IJobProcess<TData> UpdateResourceInfo(Guid? resourceId, TData data)
        {
            _jobDetails.ResourceId = resourceId;
            _jobDetails.ResourceObject = data;
            return this;
        }

        public IJobProcess<TData> UpdateReferenceInfo(object data)
        {
            _jobDetails.ReferenceObject = data;
            return this;
        }

        public IJobProcess<TData> NotifyJobStart()
        {
            _jobDetails.Description = "Approving Timesheet is in progress.";
            _jobDetails.Information = "Initializing Process.";
            _jobDetails.Status = JobStatus.InProgress;

            _eventBus.Publish(new UpdateJobEvent()
            {
                Job = _jobDetails
            });
            return this;
        }

        public IJobProcess<TData> NotifyJobCompletion()
        {
            _jobDetails.Description = "Approving Timesheet Completed.";
            _jobDetails.Information = "Processed Finished.";
            _jobDetails.EndDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            _jobDetails.Status = JobStatus.Completed;

            _eventBus.Publish(new UpdateJobEvent()
            {
                Job = _jobDetails
            });
            return this;
        }

        public IJobProcess<TData> NotifyJobFailure()
        {
            _jobDetails.Description = "Approving Timesheet Failed.";
            _jobDetails.Information = "Processed Finished.";
            _jobDetails.EndDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            _jobDetails.Status = JobStatus.Failed;

            _eventBus.Publish(new UpdateJobEvent()
            {
                Job = _jobDetails
            });
            return this;
        }
    }
}
