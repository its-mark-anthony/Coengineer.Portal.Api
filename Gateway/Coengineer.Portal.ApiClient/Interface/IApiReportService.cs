using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService
    {
        Task<ServiceCollectionResponse<ReportDto>> GetReportsAsync(DbRequest request);

        Task<ServiceEntityResponse<ReportDto>> GetReportAsync(Guid id);

        Task<ServiceEntityResponse<ReportDto>> CreateReportAsync(ReportCreateDto payload);

        Task<ServiceEntityResponse<ReportDto>> UpdateReportAsync(Guid id, ReportUpdateDto payload);

        Task<ServiceEntityResponse<ReportDto>> DeleteReportAsync(Guid id);
    }
}
