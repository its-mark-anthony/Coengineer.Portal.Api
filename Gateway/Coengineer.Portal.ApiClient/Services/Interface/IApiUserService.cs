using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiUserService : IApiClientBase
    {
        Task<Response<List<UserRoleDto>>> SearchUserRolesAsync(
            Guid userId,
            UserRolesCriteriaDto criteria);

        Task<Response<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId);

        Task<Response<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId);

        Task<Response<List<UserProjectDto>>> SearchUserProjectsAsync(
            Guid userId,
            UserProjectsCriteriaDto criteria);

        Task<Response<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId);

        Task<Response<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId);

        Task<Response<List<UserModuleApprovalPathDto>>> SearchUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteria criteria);

        Task<Response<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId);

        Task<Response<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId);

        Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
            Guid userId,
            Guid moduleId,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<SettingCategoryDto>>> SearchSettingsAsync(
            Guid id,
            UserSettingsCriteriaDto criteria);

        Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload);

        Task<Response<UserDetailsDto>> ActivateUserAsync(
            Guid id);

        Task<Response<UserDetailsDto>> DeactivateUserAsync(
            Guid id);

        Task<Response<List<UserDto>>> SearchUsersAsync(
            UsersCriteriaDto criteria,
            ApiRequester requester);

        Task<Response<UserDetailsDto>> GetUserAsync(
            Guid id);

        Task<Response<UserDetailsDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto payload);

        Task<Response<UserDetailsDto>> DeleteUserAsync(
            Guid id);
    }
}
