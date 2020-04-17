using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.User.Service
{
    public interface IUserService : IEntityService
    {
        Task<ServiceCollectionResponse<UserDto>> GetAllUsersAsync();

        Task<ServiceCollectionResponse<UserDto>> SearchUsersAsync(DbRequest request);

        Task<ServiceEntityResponse<UserDetailsDto>> GetUserAsync(Guid id);

        Task<ServiceEntityResponse<UserDto>> CreateUserAsync(UserCreateDto createEntity);

        Task<ServiceEntityResponse<UserDto>> UpdateUserAsync(Guid id, UserUpdateDto updateEntity);

        Task<ServiceEntityResponse<UserDto>> DeleteUserAsync(Guid id);
    }
}
