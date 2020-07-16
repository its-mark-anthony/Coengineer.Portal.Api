using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class ReportColumnsService
        : EntityServiceBase<AdministrationDbContext,
            ReportColumn,
            ReportColumnDto,
            ReportColumnDto,
            ReportColumnSaveDto,
            ReportColumnSaveDto>, IReportColumnsService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ReportColumnsService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
