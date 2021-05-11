using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTaskHoursService : IApiClientBase
    {
        Task<Response<List<TaskActualHoursDto>>> GetTaskActualHoursAsync(
            TimesheetEntriesCriteria request);
    }
}
