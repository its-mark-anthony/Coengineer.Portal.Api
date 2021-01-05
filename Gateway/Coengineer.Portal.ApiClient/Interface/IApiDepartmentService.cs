using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiDepartmentService
        : IApiClientFactoryBase<
            DepartmentDto,
            DepartmentDto,
            DepartmentCreateDto, 
            DepartmentUpdateDto,
            DepartmentsCriteria>
    {
    }
}
