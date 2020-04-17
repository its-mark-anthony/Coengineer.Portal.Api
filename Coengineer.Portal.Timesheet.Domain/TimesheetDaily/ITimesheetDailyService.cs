using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetDailyService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDailyDto>> GetTimesheetDailiesAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDailyDetailsDto>> GetTimesheetDailyAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDailyDto>> CreateTimesheetDailyAsync(TimesheetDailyCreateDto timesheetDaily);

        Task<ServiceEntityResponse<TimesheetDailyDto>> UpdateTimesheetDailyAsync(Guid id, TimesheetDailyUpdateDto timesheetDaily);

        Task<ServiceEntityResponse<TimesheetDailyDto>> DeleteTimesheetDailyAsync(Guid id);
    }
}
