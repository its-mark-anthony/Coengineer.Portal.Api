using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByRangeAsync(string dateFrom, string dateTo);

        Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync();

        Task<ServiceCollectionResponse<TimesheetDto>> SearchTimesheetsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetProcessEntryDto dto);
    }
}
