using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetDailyService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDailyDto>> GetTimesheetDailiesAsync();

        Task<ServiceEntityResponse<TimesheetDailyDetailsDto>> GetTimesheetDailyAsync(Guid id);

        Task<ServiceCollectionResponse<TimesheetDailyDto>> SearchTimesheetDailiesAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDailyDto>> CreateTimesheetDailyAsync(TimesheetDailyCreateDto timesheetDaily);

        Task<ServiceEntityResponse<TimesheetDailyDto>> UpdateTimesheetDailyAsync(Guid id, TimesheetDailyUpdateDto timesheetDaily);

        Task<ServiceEntityResponse<TimesheetDailyDto>> DeleteTimesheetDailyAsync(Guid id);
    }
}
