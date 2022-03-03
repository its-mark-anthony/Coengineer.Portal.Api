using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public abstract class JobExecutorBase
    {
        private readonly JobSaveDto _jobDetails;
        private readonly IEventBus _eventBus;
        private readonly List<IJobProcessor> _jobProcessors;
        private JobSummaryDto _jobSummaryDto;

        protected abstract JobExecutorConfig GetJobProcessorConfig();

        public JobExecutorBase(IEventBus eventBus)
        {
            _eventBus = eventBus;
            _jobProcessors = new List<IJobProcessor>();
            _jobDetails = new JobSaveDto()
            {
                Id = Guid.NewGuid(),
                Title = GetJobProcessorConfig().Title,
                Type = GetJobProcessorConfig().Type,
                Tasks = new List<JobTaskSaveDto>(),
            };
        }

        private bool IsNotify => !Equals(_jobSummaryDto, null);

        public JobExecutorBase UpdateJobId(Guid id)
        {
            _jobDetails.Id = id;
            return this;
        }

        public JobExecutorBase UpdateCompanyId(Guid id)
        {
            _jobDetails.CompanyId = id;
            return this;
        }

        public JobExecutorBase UpdateReferenceObject(object data)
        {
            _jobDetails.ReferenceObject = data;
            return this;
        }

        public JobExecutorBase UpdateUserInfo(Guid creatorUserId, string creatorName)
        {
            _jobDetails.CreatorId = creatorUserId;
            _jobDetails.CreatedBy = creatorName;
            return this;
        }

        public JobExecutorBase UpdateInformation(string information)
        {
            _jobDetails.Information = information;
            return this;
        }

        public JobExecutorBase UpdateJobSummary(JobSummaryDto jobSummaryDto)
        {
            _jobSummaryDto = jobSummaryDto;
            return this;
        }

        public JobSaveDto GetJobInfo()
        {
            return _jobDetails;
        }

        public void NotifyJobStart()
        {
            if (!IsNotify) return;

            _jobDetails.Description = Resource.GetString(CoreResource.JobInProgressDescription);
            _jobDetails.Information = Resource.GetString(CoreResource.JobInProgressInformation, _jobDetails.Title);
            _jobDetails.Status = JobStatus.InProgress;
            _jobDetails.StartDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

            _eventBus.Publish(new NotifyJobEvent()
            {
                Job = _jobDetails,
                SerializedUserContext = GetSerializedUserContext()
            });
        }

        public void NotifyJobEnd()
        {
            _jobDetails.EndDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

            if (_jobProcessors.IsNullOrEmpty())
            {
                // Generate job task processor in case of null provided.
                // This would always occur on individual record dispatch and not bulk.
                // The only fallback of this one is the resource object is always empty.
                GenerateTaskProcessor();
            }
            BuildJobTasks();

            // Notify inprogress job in case atleast one task is inprogress
            var hasOnGoingTask = _jobDetails.Tasks
                .Any(task => task.Status == JobStatus.InProgress);
            if (hasOnGoingTask)
            {
                _jobDetails.Status = JobStatus.InProgress;
                _eventBus.Publish(new NotifyJobEvent()
                {
                    Job = _jobDetails,
                    SerializedUserContext = GetSerializedUserContext()
                });
                return;
            }

            // Notify error job in case atleast one task has issue
            var failedTasksCount = _jobDetails.Tasks
                .Count(task => task.Status == JobStatus.Failed
                    || task.Status == JobStatus.TimedOut
                    || task.Status == JobStatus.SessionExpired);
            if (failedTasksCount > 0)
            {
                _jobDetails.Description = Resource.GetString(CoreResource.JobFailedDescription);
                _jobDetails.Information = Resource.GetString(CoreResource.JobFailedInformation, failedTasksCount);
                _jobDetails.Status = JobStatus.Failed;
                _eventBus.Publish(new NotifyJobEvent()
                {
                    Job = _jobDetails,
                    SerializedUserContext = GetSerializedUserContext()
                });
                return;
            }

            // Notify completed job
            _jobDetails.Description = Resource.GetString(CoreResource.JobCompletedDescription);
            _jobDetails.Information = Resource.GetString(CoreResource.JobCompletedInformation, _jobDetails.Tasks?.Count);
            _jobDetails.Status = JobStatus.Completed;
            _eventBus.Publish(new NotifyJobEvent()
            {
                Job = _jobDetails,
                SerializedUserContext = GetSerializedUserContext()
            });
        }

        public IJobProcessor GenerateTaskProcessor()
        {
            var jobTaskProcessor = new JobTaskProcessor();
            _jobProcessors.Add(jobTaskProcessor);
            return jobTaskProcessor;
        }

        private void BuildJobTasks()
        {
            // We always want to clear the task before processing all request
            // to make sure no item would be duplicated
            _jobDetails.Tasks.Clear();
            _jobProcessors.ForEach(jobProcessor =>
            {
                var jobTask = JobProcessorDirector.ConstructJobTask(jobProcessor);
                _jobDetails.Tasks.Add(jobTask);
            });
        }

        private string GetSerializedUserContext()
        {
            var userContext = new JobUserContext();
            userContext.Assign(new JobUserContextModel
            {
                CompanyId = _jobDetails.CompanyId.Value,
                UserId = _jobDetails.CreatorId.Value,
                FullName = _jobDetails.CreatedBy
            });
            return userContext.SerializeEntity();
        }
    }
}
