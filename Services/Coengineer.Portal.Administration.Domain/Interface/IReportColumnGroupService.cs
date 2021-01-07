using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportColumnGroupService
        : IEntityServiceBase<AdministrationDbContext,
            ReportColumnGroup,
            ReportColumnGroupDto,
            ReportColumnGroupDto,
            ReportColumnGroupSaveDto,
            ReportColumnGroupSaveDto,
            ReportColumnGroupsCriteria>
    {
    }
}
