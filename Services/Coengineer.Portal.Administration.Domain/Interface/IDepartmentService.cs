using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IDepartmentService
        : IEntityServiceBase<AdministrationDbContext,
            Department,
            DepartmentDto,
            DepartmentDto,
            DepartmentCreateDto,
            DepartmentUpdateDto,
            DepartmentsCriteria>
    {
    }
}
