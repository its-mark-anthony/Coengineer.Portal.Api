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
            DepartmentUpdateDto,
            DepartmentsCriteria>, IDepartmentService
    {
        public DepartmentService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
