using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService : IApiClientBase
    {
        Task<Response<List<ReportTemplateDto>>> GetReportTemplatesAsync();

        Task<Response<List<ReportDto>>> GetReportsAsync(
            ReportsCriteriaDto criteria);

        Task<Response<ReportDetailsDto>> GetReportAsync(Guid id);

        Task<Response<ReportGenerateResponseDto>> GenerateAsync(
            Guid id, ReportGenerateRequestDto payload);

        Task<Response<ReportExportResponseDto>> ExportAsync(
            Guid id, ReportExportRequestDto payload);

        Task<Response<ReportDetailsDto>> CreateReportAsync(
            ReportCreateDto payload);

        Task<Response<ReportDetailsDto>> UpdateReportAsync(
            Guid id,
            ReportUpdateDto payload);

        Task<Response<ReportDetailsDto>> DeleteReportAsync(
            Guid id);
    }
}
