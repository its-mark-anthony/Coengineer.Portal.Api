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
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ReportFilterService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
