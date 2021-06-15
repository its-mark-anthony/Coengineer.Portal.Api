using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiDepartmentService : IApiClientBase
    {
        Task<Response<List<DepartmentDto>>> SearchDepartmentsAsync(
            DepartmentsCriteriaDto criteria,
            ApiRequester requester);
    }
}
