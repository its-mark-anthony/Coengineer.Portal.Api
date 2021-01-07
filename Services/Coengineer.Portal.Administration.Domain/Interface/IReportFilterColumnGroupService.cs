using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportFilterColumnGroupService
        : IEntityServiceBase<AdministrationDbContext,
            ReportFilterColumnGroup,
            ReportFilterColumnGroupDto,
            ReportFilterColumnGroupDto,
            ReportFilterColumnGroupSaveDto,
            ReportFilterColumnGroupSaveDto,
            ReportFilterColumnGroupCriteria>
    {
    }
}
