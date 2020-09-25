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
            ReportColumnGroupSaveDto>, IReportColumnGroupService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ReportColumnGroupService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
