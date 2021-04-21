using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetEntryService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<TaskActualHoursDto>> GetEntryTaskActualHoursAsync(
            Request<TimesheetEntriesCriteria> request);
    }
}
