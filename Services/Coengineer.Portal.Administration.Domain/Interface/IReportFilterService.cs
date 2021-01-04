using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportFilterService
        : IEntityServiceBase<AdministrationDbContext,
            ReportFilter,
            ReportFilterDto,
            ReportFilterDto,
            ReportFilterSaveDto,
            ReportFilterSaveDto,
            ReportFiltersCriteria>
    {
    }
}
