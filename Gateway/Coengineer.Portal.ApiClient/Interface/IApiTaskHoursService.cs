using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTaskHoursService : IApiClientBase
    {
        Task<ServiceCollectionResponse<TaskActualHoursDto>> GetTaskActualHoursAsync(
            DbRequest<TimesheetEntriesCriteria> request);
    }
}
