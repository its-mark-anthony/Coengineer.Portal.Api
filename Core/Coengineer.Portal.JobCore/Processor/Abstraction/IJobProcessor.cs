using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.JobCore
{
    public interface IJobProcessor
    {
        IJobProcessor SetResourceId(Guid id);

        IJobProcessor SetResourceObject(object resource);

        IJobProcessor SetEstimatedTime(int timeInSeconds);

        IJobProcessor SetStatus(JobStatus status);

        IJobProcessor SetDescription(string description);

        IJobProcessor SetInformation(string information);
    }
}
