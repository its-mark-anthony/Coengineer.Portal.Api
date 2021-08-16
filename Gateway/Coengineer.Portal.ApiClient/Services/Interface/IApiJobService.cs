using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiJobService : IApiClientBase
    {
        Task<Response<List<JobDto>>> GetAllAsync(
            JobsCriteriaDto criteria);

        Task<Response<JobConnectionDto>> GetConnectionAsync();
    }
}
