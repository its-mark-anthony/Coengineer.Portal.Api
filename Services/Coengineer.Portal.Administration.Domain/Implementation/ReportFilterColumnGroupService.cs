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
            ReportFilterColumnGroupSaveDto>,
        IReportFilterColumnGroupService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ReportFilterColumnGroupService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
