using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService : IApiClientBase
    {
        Task<Response<GenerateReportResponseDto>> GenerateAsync(
            Guid id, 
            GenerateReportRequestDto payload);

        Task<Response<ExportReportResponseDto>> ExportAsync(
            Guid id, 
            ExportReportRequestDto payload);

        Task<Response<List<ModuleTemplateDto>>> SearchModuleTemplatesAsync(
            ModuleTemplatesCriteriaDto criteria);

        Task<Response<ReportDetailsDto>> GetReportAsync(
            Guid id);

        Task<Response<List<ReportDto>>> SearchReportsAsync(
            ReportsCriteriaDto criteria);

        Task<Response<ReportDetailsDto>> CreateReportAsync(
            ReportCreateDto payload);

        Task<Response<ReportDetailsDto>> UpdateReportAsync(
            Guid id,
            ReportUpdateDto payload);

        Task<Response<ReportDetailsDto>> DeleteReportAsync(
            Guid id);
    }
}
