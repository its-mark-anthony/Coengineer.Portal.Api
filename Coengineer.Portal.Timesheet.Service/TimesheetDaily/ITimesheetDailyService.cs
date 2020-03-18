using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Service
{
    public interface ITimesheetDailyService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDailyDto>> GetTimesheetDailies(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDailyDto>> GetTimesheetDaily(Guid id);

        Task<ServiceEntityResponse<TimesheetDailyDto>> CreateTimesheetDaily(TimesheetDailyCreateDto timesheetDaily);

        Task<ServiceEntityResponse<TimesheetDailyDto>> UpdateTimesheetDaily(Guid id, TimesheetDailyUpdateDto timesheetDaily);

        Task<ServiceEntityResponse<TimesheetDailyDto>> DeleteTimesheetDaily(Guid id);
    }
}
