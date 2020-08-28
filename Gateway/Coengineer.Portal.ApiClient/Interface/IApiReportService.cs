using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService : IApiClientFactoryBase<
        ReportDto, 
        ReportDetailsDto, 
        ReportCreateDto, 
        ReportUpdateDto>
    {
        Task<ServiceCollectionResponse<TimesheetReportDto>> GenerateTimesheetReport(Guid id, TimesheetReportDto payload, Paging paging);
        Task<ServiceCollectionResponse<TimeoffReportDto>> GenerateTimeoffReport(Guid id, TimeoffReportDto payload, Paging paging);
    }
}
