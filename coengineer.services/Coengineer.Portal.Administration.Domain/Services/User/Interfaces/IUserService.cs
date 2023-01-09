using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IUserService : IEntityServiceBase
    {
        Task<Response<List<UserDto>>> GetUsersAsync(
            UsersCriteriaDto request);

        Task<Response<UserDetailsDto>> GetUserAsync(Guid id);

        Task<Response<UserDetailsDto>> CreateUserAsync(
            UserCreateDto createEntity);

        Task<Response<IdResponseDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto updatePayload);

        Task<Response<bool>> DeleteEntityAsync(Guid id);

        Task<Response<UserIdentityDto>> GetUserIdentityAsync();

        Task<Response<UserIdentityDto>> GetUserIdentityByIdAsync(Guid id);


        Task<Response<List<UserProjectDto>>> GetAllUserProjectsAsync(
            Guid userId,
            UserProjectsCriteriaDto criteria);

        Task<Response<IdResponseDto>> AssignUserProjectAsync(Guid userId, Guid projectId);

        Task<Response<bool>> DeleteUserProjectAsync(Guid userId, Guid projectId);

        Task<Response<List<UserModuleApprovalPathDto>>> GetUserModuleApprovalPathsAsync(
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
            Guid id,
            EntityType targetEntityType);

        Task<Response<List<SettingCategoryDto>>> GetUserSettingsAsync();

        Task<Response<List<SettingCategoryDto>>> UpdateUserSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload);

        Task<Response<IdResponseDto>> ActivateUserAsync(
            Guid id);

        Task<Response<IdResponseDto>> DeactivateUserAsync(
            Guid id);

        Task<Response<UserStatusDto>> GetUserStatusAsync(Guid id);

        Task<Response<bool>> CloseUserPendingApprovalsAsync(Guid id);
    }
}
