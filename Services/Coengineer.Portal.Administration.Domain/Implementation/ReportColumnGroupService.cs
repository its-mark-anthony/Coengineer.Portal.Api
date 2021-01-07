using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class ReportColumnGroupService
        : EntityServiceBase<AdministrationDbContext,
            ReportColumnGroup,
            ReportColumnGroupDto,
            ReportColumnGroupDto,
            ReportColumnGroupSaveDto,
            ReportColumnGroupSaveDto,
            ReportColumnGroupsCriteria>, IReportColumnGroupService
    {
        public ReportColumnGroupService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
