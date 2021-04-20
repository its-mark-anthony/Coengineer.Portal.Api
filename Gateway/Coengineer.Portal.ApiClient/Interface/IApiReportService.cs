using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService : IApiClientFactoryBase<
        ReportDto, 
        ReportDetailsDto, 
        ReportCreateDto, 
        ReportUpdateDto,
        ReportsCriteria>
    {
        Task<ServiceEntityResponse<GenerateReportResponseDto>> GenerateAsync(
            Guid id, 
            GenerateReportRequestDto payload);

        Task<ServiceEntityResponse<ExportReportResponseDto>> ExportAsync(
            Guid id, 
            ExportReportRequestDto payload);

        Task<ServiceCollectionResponse<ModuleTemplateDto>> SearchModuleTemplatesAsync(
            ModuleTemplatesCriteria criteria);
    }
}
