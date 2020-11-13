using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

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

        Task<ServiceCollectionResponse<UserRoleDto>> GetUserRolesAsync(Guid userId, DbRequest request);

        Task<ServiceEntityResponse<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId);

        Task<ServiceEntityResponse<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId);

        Task<ServiceCollectionResponse<UserProjectDto>> GetUserProjectsAsync(Guid userId, DbRequest request);

        Task<ServiceEntityResponse<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId);

        Task<ServiceEntityResponse<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId);

        Task<ServiceCollectionResponse<UserModuleApprovalPathDto>> GetUserModuleApprovalPathsAsync(
            Guid userId, 
            DbRequest request);

        Task<ServiceEntityResponse<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId);

        Task<ServiceEntityResponse<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
            Guid id,
            Guid moduleId);
    }
}
