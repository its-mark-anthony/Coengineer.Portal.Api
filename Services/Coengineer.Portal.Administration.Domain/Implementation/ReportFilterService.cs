using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class ReportFilterService
        : EntityServiceBase<AdministrationDbContext,
            ReportFilter,
            ReportFilterDto,
            ReportFilterDto,
            ReportFilterSaveDto,
            ReportFilterSaveDto>, IReportFilterService
    {
        public ReportFilterService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
