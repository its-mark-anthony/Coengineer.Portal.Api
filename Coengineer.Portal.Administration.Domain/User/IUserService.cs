using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IUserService : IEntityService
    {
        Task<ServiceCollectionResponse<UserDto>> GetAllUsersAsync(DbRequest request);

        Task<ServiceEntityResponse<UserDetailsDto>> GetUserAsync(Guid id);

        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();

        Task<ServiceEntityResponse<UserDto>> CreateUserAsync(UserCreateDto createEntity);

        Task<ServiceEntityResponse<UserDto>> UpdateUserAsync(Guid id, UserUpdateDto updateEntity);

        Task<ServiceEntityResponse<UserDto>> DeleteUserAsync(Guid id);
    }
}
