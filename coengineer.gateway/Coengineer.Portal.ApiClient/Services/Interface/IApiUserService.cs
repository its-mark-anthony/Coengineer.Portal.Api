using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiUserService : IApiClientBase
    {
        Task<Response<List<UserProjectDto>>> GetAllUserProjectsAsync(
            Guid userId,
            UserProjectsCriteriaDto criteria);

        Task<Response<IdResponseDto>> AssignUserProjectAsync(
            Guid userId,
            Guid projectId);

        Task<Response<bool>> DeleteUserProjectAsync(
            Guid userId,
            Guid projectId);

        Task<Response<List<UserModuleApprovalPathDto>>> GetAllUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteriaDto criteria);

        Task<Response<IdResponseDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            EntityType targetEntityType);

        Task<Response<bool>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            EntityType targetEntityType);

        Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
            Guid userId,
            EntityType targetEntityType,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<SettingCategoryDto>>> GetSettingsAsync();

        Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload);

        Task<Response<IdResponseDto>> ActivateUserAsync(Guid id);

        Task<Response<IdResponseDto>> DeactivateUserAsync(Guid id);

        Task<Response<List<UserDto>>> SearchUsersAsync(
            UsersCriteriaDto criteria,
            ApiRequester requester);

        Task<Response<UserDetailsDto>> GetUserAsync(Guid id);

        Task<Response<IdResponseDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto payload);

        Task<Response<bool>> DeleteUserAsync(Guid id);

        Task<Response<UserStatusDto>> GetUserStatusAsync(Guid id);

        Task<Response<bool>> CloseUserPendingApprovalAsync(Guid id);
    }
}
