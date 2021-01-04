using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class ReportFilterColumnGroupService
        : EntityServiceBase<AdministrationDbContext,
            ReportFilterColumnGroup,
            ReportFilterColumnGroupDto,
            ReportFilterColumnGroupDto,
            ReportFilterColumnGroupSaveDto,
            ReportFilterColumnGroupSaveDto,
            ReportFilterColumnGroupCriteria>, IReportFilterColumnGroupService
    {
        public ReportFilterColumnGroupService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
