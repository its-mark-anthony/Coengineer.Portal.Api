using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiJobService : IApiClientBase
    {
        Task<Response<List<JobDto>>> SearchJobsAsync(
            JobsCriteriaDto criteria);

        Task<Response<JobConnectionDto>> GetConnectionAsync();
    }
}
