using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ITimesheetEntryService : IEntityServiceBase
    {
        Task<Response<List<TaskActualHoursDto>>> GetEntryTaskActualHoursAsync(
            Request<TimesheetEntriesCriteria> request);
    }
}
