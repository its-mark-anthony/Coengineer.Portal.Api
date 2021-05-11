using System;
using System.Collections.Generic;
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
        ReportUpdateDto,
        ReportsCriteria>
    {
        Task<Response<GenerateReportResponseDto>> GenerateAsync(
            Guid id, 
            GenerateReportRequestDto payload);

        Task<Response<ExportReportResponseDto>> ExportAsync(
            Guid id, 
            ExportReportRequestDto payload);

        Task<Response<List<ModuleTemplateDto>>> SearchModuleTemplatesAsync(
            ModuleTemplatesCriteria criteria);
    }
}
