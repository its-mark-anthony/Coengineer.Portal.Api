using System;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.JobCore
{
    public class JobTaskProcessor : IJobProcessor
    {
        private string _description;
        private string _information;
        private int _ectInSeconds;
        private Guid _resourceId;
        private object _resourceObject;
        private JobStatus _status;

        public IJobProcessor SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public IJobProcessor SetInformation(string information)
        {
            _information = information;
            return this;
        }

        public IJobProcessor SetEstimatedTime(int timeInSeconds)
        {
            _ectInSeconds = timeInSeconds;
            return this;
        }

        public IJobProcessor SetResourceId(Guid id)
        {
            _resourceId = id;
            return this;
        }

        public IJobProcessor SetResourceObject(object resource)
        {
            _resourceObject = resource;
            return this;
        }

        public IJobProcessor SetStatus(JobStatus status)
        {
            _status = status;
            return this;
        }

        public JobTaskSaveDto BuildJobTask()
        {
            var jobTaskDetails = new JobTaskSaveDto()
            {
                Information = _information,
                Description = _description,
                EctInSeconds = _ectInSeconds,
                Status = _status,
                ResourceId = _resourceId,
                ResourceObject = _resourceObject,
                StartDate = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            };
            return jobTaskDetails;
        }
    }
}
