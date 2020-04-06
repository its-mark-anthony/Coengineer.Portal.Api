using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.User.Service
{
    public interface IUserService : IEntityService
    {
        Task<ServiceCollectionResponse<UserDto>> GetUsers(DbRequest request);

        Task<ServiceEntityResponse<UserDetailsDto>> GetUser(Guid id);

        Task<ServiceEntityResponse<UserDto>> CreateUser(UserCreateDto createEntity);

        Task<ServiceEntityResponse<UserDto>> UpdateUser(Guid id, UserUpdateDto updateEntity);

        Task<ServiceEntityResponse<UserDto>> DeleteUser(Guid id);
    }
}
