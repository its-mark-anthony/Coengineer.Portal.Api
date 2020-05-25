using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto dto);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, string comment);
    }
}
