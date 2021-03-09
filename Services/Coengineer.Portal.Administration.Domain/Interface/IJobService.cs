using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IJobService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<JobDto>> GetEntitiesAsync(
            DbRequest<JobsCriteria> request);

        Task<ServiceEntityResponse<JobConnectionDto>> GetConnectionAsync();
    }
}
