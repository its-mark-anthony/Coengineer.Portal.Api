using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiRoleService : IApiClientFactoryBase<
        RoleDto,
        RoleDto,
        ReportCreateDto,
        ReportUpdateDto>
    {
    }
}
