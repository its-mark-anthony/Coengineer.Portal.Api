using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IDepartmentService : IEntityServiceBase
    {
        Task<Response<List<DepartmentDto>>> GetDepartmentsAsync(
            Request<DepartmentsCriteria> request);
    }
}
