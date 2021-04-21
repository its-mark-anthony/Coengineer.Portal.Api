using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IJobService : IEntityServiceBase
    {
        Task<Response<List<JobDto>>> GetEntitiesAsync(
            Request<JobsCriteria> request);

        Task<Response<JobConnectionDto>> GetConnectionAsync();
    }
}
