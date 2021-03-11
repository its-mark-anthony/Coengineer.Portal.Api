using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IPositionService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<PositionDto>> GetEntitiesAsync(
            DbRequest<PositionsCriteria> request);
    }
}
