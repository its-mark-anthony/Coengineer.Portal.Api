using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetProcessEntryDto dto);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, string comment);
    }
}
