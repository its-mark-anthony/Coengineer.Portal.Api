using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportTemplateService
        : IEntityServiceBase<AdministrationDbContext,
            ReportTemplate,
            ReportTemplateDto,
            ReportTemplateDto,
            ReportTemplateSaveDto,
            ReportTemplateSaveDto>
    {
    }
}
