using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ITaskService : IEntityServiceBase
    {
        Task<Response<List<ProjectTaskDto>>> GetTasksAsync(
            Request<ProjectTasksCriteria> request);

        Task<Response<EntitySummaryResponseDto>> GetTaskIdsByProjects(
            ProjectTaskIdRequestDto request);

        Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            ProjectTaskUpdateDto update);
    }
}
