using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync();

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByRangeAsync(string dateFrom, string dateTo);

        Task<ServiceCollectionResponse<TimesheetDto>> SearchTimesheetsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDto>> CreateTimesheetAsync(TimesheetCreateDto createEntity);

        Task<ServiceEntityResponse<TimesheetDto>> UpdateTimesheetAsync(Guid id, TimesheetUpdateDto updateEntity);

        Task<ServiceEntityResponse<TimesheetDto>> DeleteTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesshetAsync(TimesheetProcessEntryDto dto);
    }
}
