using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetEntryService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<TaskActualHoursDto>> GetEntryTaskActualHoursAsync(DbRequest<TimesheetEntriesCriteria> request);
    }
}
