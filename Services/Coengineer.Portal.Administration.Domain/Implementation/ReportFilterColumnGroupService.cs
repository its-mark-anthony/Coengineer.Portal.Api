using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration
{
    public class ReportFilterColumnGroupService
        : EntityServiceBase<AdministrationDbContext>, IReportFilterColumnGroupService
    {
        public ReportFilterColumnGroupService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
