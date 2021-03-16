using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiUserService : IApiClientFactoryBase<
        UserDto,
        UserDetailsDto,
        UserCreateDto,
        UserUpdateDto,
        UsersCriteria>
    {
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
            Guid userId,
            Guid moduleId,
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceCollectionResponse<SettingCategoryDto>> GetSettingsAsync(
            Guid id,
            DbRequest<UserSettingsCriteria> request);

        Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);

        Task<ServiceEntityResponse<UserDetailsDto>> ActivateUserAsync(
            Guid id);

        Task<ServiceEntityResponse<UserDetailsDto>> DeactivateUserAsync(
            Guid id);
    }
}
