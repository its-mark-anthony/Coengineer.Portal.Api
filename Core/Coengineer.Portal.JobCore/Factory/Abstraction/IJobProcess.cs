using System;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.JobCore
{
    public interface IJobProcess<TData>
    {
        JobSaveDto GetJobInfo();

        IJobProcess<TData> UpdateJobId(Guid jobId);

        IJobProcess<TData> UpdateResourceInfo(Guid? resourceId, TData data);

        IJobProcess<TData> UpdateReferenceInfo(object data);

        IJobProcess<TData> NotifyJobStart();

        IJobProcess<TData> NotifyJobCompletion();

        IJobProcess<TData> NotifyJobFailure();
    }
}
