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

        Task<ServiceEntityResponse<TimesheetDto>> CreateTimesheetAsync(TimesheetCreateDto createEntity);

        Task<ServiceEntityResponse<TimesheetDto>> UpdateTimesheetAsync(Guid id, TimesheetUpdateDto updateEntity);

        Task<ServiceEntityResponse<TimesheetDto>> DeleteTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetProcessEntryDto dto);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, string comment);
    }
}
