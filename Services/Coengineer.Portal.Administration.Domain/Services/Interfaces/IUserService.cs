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
            Request<UsersCriteria> request);

        Task<Response<UserDetailsDto>> GetUserAsync(Guid id);

        Task<Response<UserDetailsDto>> CreateUserAsync(
            UserCreateDto createEntity);

        Task<Response<UserDetailsDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto updatePayload);

        Task<Response<UserDetailsDto>> DeleteEntityAsync(Guid id);

        Task<Response<UserIdentityDto>> GetUserIdentityAsync();

        Task<Response<UserIdentityDto>> GetUserIdentityByIdAsync(Guid id);

        Task<Response<List<UserRoleDto>>> GetUserRolesAsync(
            Guid userId,
            Request<UserRolesCriteria> request);

        Task<Response<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId);

        Task<Response<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId);

        Task<Response<List<UserProjectDto>>> GetAllUserProjectsAsync(
            Guid userId,
            Request<UserProjectsCriteria> request);

        Task<Response<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId);

        Task<Response<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId);

        Task<Response<List<UserModuleApprovalPathDto>>> GetUserModuleApprovalPathsAsync(
            Guid userId,
            Request<UserModuleApprovalPathsCriteria> request);

        Task<Response<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId);

        Task<Response<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId);

        Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
            Guid id,
            Guid moduleId);

        Task<Response<List<SettingCategoryDto>>> GetUserSettingsAsync();

        Task<Response<List<SettingCategoryDto>>> UpdateUserSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload);

        Task<Response<UserDetailsDto>> ActivateUserAsync(
            Guid id);

        Task<Response<UserDetailsDto>> DeactivateUserAsync(
            Guid id);
    }
}
