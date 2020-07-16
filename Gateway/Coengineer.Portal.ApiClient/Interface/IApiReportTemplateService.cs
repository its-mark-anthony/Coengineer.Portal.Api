using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportTemplateService
        : IApiClientFactoryBase<ReportTemplateDto,
            ReportTemplateDto,
            ReportTemplateSaveDto,
            ReportTemplateSaveDto>
    {
    }
}
