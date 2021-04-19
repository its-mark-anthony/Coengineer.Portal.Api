using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiUserService : IApiClientFactoryBase<
        UserDto,
        UserDetailsDto,
        UserCreateDto,
        UserUpdateDto,
        UsersCriteria>
    {
        Task<ServiceCollectionResponse<UserRoleDto>> SearchUserRolesAsync(
            Guid userId,
            UserRolesCriteria criteria,
            Paging paging);

        Task<ServiceEntityResponse<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId);

        Task<ServiceEntityResponse<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId);

        Task<ServiceCollectionResponse<UserProjectDto>> SearchUserProjectsAsync(
            Guid userId,
            UserProjectsCriteria criteria,
            Paging paging);

        Task<ServiceEntityResponse<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId);

        Task<ServiceEntityResponse<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId);

        Task<ServiceCollectionResponse<UserModuleApprovalPathDto>> SearchUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteria criteria,
            Paging paging);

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

        Task<ServiceCollectionResponse<SettingCategoryDto>> SearchSettingsAsync(
            Guid id,
            UserSettingsCriteria criteria,
            Paging paging);

        Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);

        Task<ServiceEntityResponse<UserDetailsDto>> ActivateUserAsync(
            Guid id);

        Task<ServiceEntityResponse<UserDetailsDto>> DeactivateUserAsync(
            Guid id);
    }
}
