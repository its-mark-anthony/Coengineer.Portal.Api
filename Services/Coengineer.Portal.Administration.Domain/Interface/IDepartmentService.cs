using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IDepartmentService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<DepartmentDto>> GetEntitiesAsync(
            DbRequest<DepartmentsCriteria> request);
    }
}
