using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IUserService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<UserDto>> GetEntitiesAsync(
            DbRequest<UsersCriteria> request);

        Task<ServiceEntityResponse<UserDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceEntityResponse<UserDetailsDto>> CreateEntityAsync(
            UserCreateDto createEntity);

        Task<ServiceEntityResponse<UserDetailsDto>> UpdateEntityAsync(
            Guid id,
            UserUpdateDto updatePayload);

        Task<ServiceEntityResponse<UserDetailsDto>> DeleteEntityAsync(Guid id);

        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();

        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityByIdAsync(Guid id);

        Task<ServiceCollectionResponse<UserRoleDto>> GetUserRolesAsync(
            Guid userId,
            DbRequest<UserRolesCriteria> request);

        Task<ServiceEntityResponse<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId);

        Task<ServiceEntityResponse<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId);

        Task<ServiceCollectionResponse<UserProjectDto>> GetUserProjectsAsync(
            Guid userId,
            DbRequest<UserProjectsCriteria> request);

        Task<ServiceEntityResponse<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId);

        Task<ServiceEntityResponse<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId);

        Task<ServiceCollectionResponse<UserModuleApprovalPathDto>> GetUserModuleApprovalPathsAsync(
            Guid userId,
            DbRequest<UserModuleApprovalPathsCriteria> request);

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

        Task<ServiceCollectionResponse<SettingCategoryDto>> GetUserSettingsAsync(
            Guid id,
            DbRequest<UserSettingsCriteria> request);

        Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateUserSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);

        Task<ServiceEntityResponse<UserDetailsDto>> ActivateUserAsync(
            Guid id);

        Task<ServiceEntityResponse<UserDetailsDto>> DeactivateUserAsync(
            Guid id);
    }
}
