using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectManagerService : IApiClientBase
    {
        Task<Response<ProjectManagerDetailsDto>> GetProjectManagerAsync(
            Guid id,
            ApiRequester requester);

        Task<Response<List<ProjectManagerDto>>> SearchProjectManagersAsync(
            ProjectManagersCriteria criteria,
            ApiRequester requester);

        Task<Response<List<ProjectManagerDto>>> SearchProjectManagersAsync(
            ProjectManagersCriteriaDto criteria,
            ApiRequester requester);
    }
}
