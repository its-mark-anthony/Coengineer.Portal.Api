using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiUserService : IApiClientFactoryBase<
        UserDto,
        UserDto,
        UserCreateDto,
        UserUpdateDto>
    {
    }
}
