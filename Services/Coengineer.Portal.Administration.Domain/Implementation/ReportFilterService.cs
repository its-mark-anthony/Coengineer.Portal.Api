using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration
{
    public class ReportFilterService
        : EntityServiceBase<AdministrationDbContext>, IReportFilterService
    {
        public ReportFilterService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
