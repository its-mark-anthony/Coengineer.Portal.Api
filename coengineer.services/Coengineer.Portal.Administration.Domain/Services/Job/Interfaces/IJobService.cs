using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IJobService : IEntityServiceBase
    {
        Task<Response<List<JobDto>>> GetJobsAsync(
            JobsCriteriaDto criteria);

        Task<Response<JobConnectionDto>> GetConnectionAsync();

        Task<Response<JobDto>> SaveJobAsync(Guid? id, JobSaveDto payload);
    }
}
