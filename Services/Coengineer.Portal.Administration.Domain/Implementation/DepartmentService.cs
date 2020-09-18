using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class DepartmentService
        : EntityServiceBase<AdministrationDbContext,
            Department,
            DepartmentDto,
            DepartmentDto,
            DepartmentCreateDto,
            DepartmentUpdateDto>,
        IDepartmentService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public DepartmentService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
