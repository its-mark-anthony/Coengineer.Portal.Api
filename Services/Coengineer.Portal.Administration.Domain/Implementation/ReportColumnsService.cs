using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration
{
    public class ReportColumnsService
        : EntityServiceBase<AdministrationDbContext>, IReportColumnsService
    {
        public ReportColumnsService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
