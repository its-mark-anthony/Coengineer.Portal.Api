using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectTaskService : IApiClientBase
    {
        Task<Response<List<ProjectTaskDto>>> GetProjectTasksAsync(
            Guid projectId,
            ProjectTasksCriteria request);

        Task<Response<EntitySummaryResponseDto>> SearchTaskIdsAsync(
            ProjectTaskIdRequestDto request);
    }
}
