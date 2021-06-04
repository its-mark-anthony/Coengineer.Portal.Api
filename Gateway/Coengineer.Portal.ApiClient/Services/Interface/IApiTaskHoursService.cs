using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    [Obsolete("This is not necessary, the endpoint is similar to TimesheetUrl, " +
        "just put the obtainment in timesheets api service instead." +
        "If this causing circular dependency, consider creating other endpoint to associated microservice")]
    public interface IApiTaskHoursService : IApiClientBase
    {
        Task<Response<List<TaskActualHoursDto>>> GetTaskActualHoursAsync(
            TimesheetEntriesCriteria request);
    }
}
