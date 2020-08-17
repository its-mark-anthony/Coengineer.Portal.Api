using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IUserService : IEntityServiceBase<
        AdministrationDbContext, 
        User, 
        UserDto, 
        UserDetailsDto, 
        UserCreateDto, 
        UserUpdateDto>
    {
        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();

        Task<ServiceEntityResponse<UserDetailsDto>> AssignUserRole(Guid userId, Guid roleId);

        Task<ServiceEntityResponse<UserDetailsDto>> DeleteUserRole(Guid userId, Guid roleId);

        Task<ServiceEntityResponse<UserDetailsDto>> AssignUserProject(Guid userId, Guid projectId);

        Task<ServiceEntityResponse<UserDetailsDto>> DeleteUserProject(Guid userId, Guid projectId);
    }
}
