using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.FeatureManagement;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class UserService : EntityServiceBase<AdministrationDbContext>, IUserService
    {
        private readonly IEventBus _eventBus;
        private readonly IFeatureOperation _featureOperation;

        private readonly IUserListQuery _userQuery;
        private readonly IUserDetailsQuery _userDetailsQuery;
        private readonly IUserIdentityQuery _userIdentityQuery;
        private readonly IUserProjectQuery _userProjectQuery;
        private readonly IUserModuleApprovalPathQuery _userModuleApprovalPathQuery;
        private readonly IUserApprovalPathDetailsQuery _userApprovalPathDetailsQuery;
        private readonly IUserSettingQuery _userSettingQuery;
        private readonly IUserStatusQuery _userStatusQuery;

        private readonly IUserCreateCommand _userCreateCommand;
        private readonly IUserUpdateCommand _userUpdateCommand;
        private readonly IUserDeleteCommand _userDeleteCommand;
        private readonly IUserActivateCommand _userActiveUpdateCommand;
        private readonly IUserDeactivateCommand _userDeactivateCommand;
        private readonly IUserProjectAssignCommand _userProjectAssignCommand;
        private readonly IUserProjectDeleteCommand _userProjectDeleteCommand;
        private readonly IUserModuleApprovalPathAssignCommand _userModuleApprovalPathAssignCommand;
        private readonly IUserModuleApprovalPathDeleteCommand _userModuleApprovalPathDeleteCommand;
        private readonly IUserSettingUpdateCommand _userSettingUpdateCommand;
        private readonly ISettingUserSaveCommand _settingUserSaveCommand;

        private readonly IApprovalService _approvalService;

        public UserService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<UserService> logger,

            IUserListQuery userQuery,
            IUserDetailsQuery userDetailsQuery,
            IUserIdentityQuery userIdentityQuery,
            IUserProjectQuery userProjectQuery,
            IUserModuleApprovalPathQuery userModuleApprovalPathQuery,
            IUserApprovalPathDetailsQuery userApprovalPathDetailsQuery,
            IUserSettingQuery userSettingQuery,
            IUserStatusQuery userStatusQuery,

            IUserCreateCommand userCreateCommand,
            IUserUpdateCommand userUpdateCommand,
            IUserDeleteCommand userDeleteCommand,
            IUserActivateCommand userActiveUpdateCommand,
            IUserDeactivateCommand userDeactivateCommand,
            IUserProjectAssignCommand userProjectAssignCommand,
            IUserProjectDeleteCommand userProjectDeleteCommand,
            IUserModuleApprovalPathAssignCommand userModuleApprovalPathAssignCommand,
            IUserModuleApprovalPathDeleteCommand userModuleApprovalPathDeleteCommand,
            IUserSettingUpdateCommand userSettingUpdateCommand,
            ISettingUserSaveCommand settingUserSaveCommand,

            IApprovalService approvalService,

            IEventBus eventBus,
            IFeatureOperation featureOperation)
            : base(context, context.UserContext, mapper, logger)
        {
            _userQuery = userQuery;
            _userDetailsQuery = userDetailsQuery;
            _userIdentityQuery = userIdentityQuery;
            _userProjectQuery = userProjectQuery;
            _userModuleApprovalPathQuery = userModuleApprovalPathQuery;
            _userApprovalPathDetailsQuery = userApprovalPathDetailsQuery;
            _userSettingQuery = userSettingQuery;
            _userStatusQuery = userStatusQuery;

            _userCreateCommand = userCreateCommand;
            _userUpdateCommand = userUpdateCommand;
            _userDeleteCommand = userDeleteCommand;
            _userActiveUpdateCommand = userActiveUpdateCommand;
            _userDeactivateCommand = userDeactivateCommand;
            _userProjectAssignCommand = userProjectAssignCommand;
            _userProjectDeleteCommand = userProjectDeleteCommand;
            _userModuleApprovalPathAssignCommand = userModuleApprovalPathAssignCommand;
            _userModuleApprovalPathDeleteCommand = userModuleApprovalPathDeleteCommand;
            _userSettingUpdateCommand = userSettingUpdateCommand;
            _settingUserSaveCommand = settingUserSaveCommand;

            _approvalService = approvalService;

            _eventBus = eventBus;
            _featureOperation = featureOperation;
        }

        public async Task<Response<List<UserDto>>> GetUsersAsync(
            UsersCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<UserListCriteria>(criteria);
                var userList = await _userQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _userQuery.GetTotalCount();

                return Response<List<UserDto>>.Success(userList, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<UserDto>>.BadRequestError(
                    $"Error while retrieving users.");
            }
        }

        public async Task<Response<UserDetailsDto>> GetUserAsync(Guid id)
        {
            try
            {
                var userDetail = await Task.Run(() => _userDetailsQuery
                    .GetQuery(new UserDetailsCriteria() { Id = id })
                    .FirstOrDefault());

                return Response<UserDetailsDto>.Success(userDetail);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserDetailsDto>.BadRequestError(
                    $"Error while retrieving user with id {id}.");
            }
        }

        public async Task<Response<UserDetailsDto>> CreateUserAsync(
            UserCreateDto createEntity)
        {
            try
            {
                var validationErrors = ValidateProperties(createEntity);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<UserDetailsDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<UserCreateCommandModel>(createEntity);
                await _userCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _userCreateCommand.GetResult();

                // Create User Settings
                var settingCommandModel = new SettingUserSaveCommandModel
                {
                    UserId = entityResult.Id,
                    Key = ApiConstants.SettingUserGeneral,
                    Value = SettingUserRefDto.Default
                };
                await _settingUserSaveCommand.ExecuteAsync(settingCommandModel);

                return await GetUserAsync(entityResult.Id);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserDetailsDto>.BadRequestError(
                    $"Error while creating a new user.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto updatePayload)
        {
            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<UserUpdateCommandModel>(updatePayload);
                commandModel.UserId = id;
                await _userUpdateCommand.ExecuteAsync(commandModel);

                var entityResult = _userUpdateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating user with id {id}.");
            }
        }

        public async Task<Response<bool>> DeleteEntityAsync(Guid id)
        {
            try
            {
                var commandModel = new UserDeleteCommandModel() { UserId = id };
                await _userDeleteCommand.ExecuteAsync(commandModel);

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting user with id: {id}.");
            }
        }

        public async Task<Response<UserIdentityDto>> GetUserIdentityByIdAsync(Guid id)
        {
            try
            {
                var userDetail = await _userIdentityQuery
                    .GetQuery(new UserIdentityCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (userDetail == null)
                {
                    Logger.LogError("User Identity with ID: {id} is not found. Please try again.", id);
                    return Response<UserIdentityDto>.NotFoundError(
                        $"User with id {id} is not found.");
                }

                return Response<UserIdentityDto>.Success(userDetail);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserIdentityDto>.BadRequestError(
                    $"Error while retrieving user identity with id {id}.");
            }
        }

        public async Task<Response<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                // Get the user identity and return immediately once it was found
                async Task<Response<UserIdentityDto>> queryUserFunc()
                {
                    // Get the user identity and return immediately once it was found
                    var userDetail = await _userIdentityQuery
                        .GetQuery(new UserIdentityCriteria() { Email = UserContext.Email })
                        .FirstOrDefaultAsync();

                    if (!Equals(userDetail, null))
                    {
                        userDetail.Permissions = UserContext.Permissions;
                        userDetail.Roles = UserContext.Roles;
                        userDetail.IsManager = UserContext.IsManager();
                        userDetail.IsApprover = UserContext.IsApprover();
                        userDetail.Features = await _featureOperation.GetEnabledFeaturesAsync();
                    }
                    return Response<UserIdentityDto>.Success(userDetail);
                }
                var queryResult = await queryUserFunc();
                if (queryResult.Succeeded && !Equals(queryResult.Data, null)) { return queryResult; }

                // Create User for the first time
                var userCreateCommandModel = Mapper.Map<UserCreateCommandModel>(UserContext);
                await _userCreateCommand.ExecuteAsync(userCreateCommandModel);
                var entityResult = _userCreateCommand.GetResult();

                // Reprocess query to get the latest content including all the required permissions
                return await queryUserFunc();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserIdentityDto>.BadRequestError(
                    $"Error while retrieving/creating user identity with email {UserContext.Email}.");
            }
        }

        public async Task<Response<List<UserProjectDto>>> GetAllUserProjectsAsync(
            Guid userId,
            UserProjectsCriteriaDto criteria)
        {
            try
            {
                criteria.UserId = userId;
                var listCriteria = Mapper.Map<UserProjectCriteria>(criteria);
                var userProjects = await _userProjectQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _userProjectQuery.GetTotalCount();

                return Response<List<UserProjectDto>>.Success(userProjects, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<UserProjectDto>>.BadRequestError(
                    $"Error while retrieving user projects with user id {userId}.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserProjectAsync(
            Guid userId,
            Guid projectId)
        {
            try
            {
                await _userProjectAssignCommand.ExecuteAsync(
                    new UserProjectAssignCommandModel() { UserId = userId, ProjectId = projectId });

                var entityResult = _userProjectAssignCommand.GetResult();

                _eventBus.Publish(new UpdateApproverEvent() { UserId = userId });

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while assigning role for user with id: {userId}.");
            }
        }

        public async Task<Response<bool>> DeleteUserProjectAsync(
            Guid userId,
            Guid projectId)
        {
            try
            {
                await _userProjectDeleteCommand.ExecuteAsync(
                    new UserProjectDeleteCommandModel() { UserId = userId, ProjectId = projectId });

                var entityResult = _userProjectDeleteCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while removing a project for user with id: {userId}.");
            }
        }

        public async Task<Response<List<UserModuleApprovalPathDto>>> GetUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteriaDto criteria)
        {
            try
            {
                criteria.UserId = userId;
                var listCriteria = Mapper.Map<UserModuleApprovalPathCriteria>(criteria);
                var userModuleApprovalPaths = await _userModuleApprovalPathQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _userModuleApprovalPathQuery.GetTotalCount();

                return Response<List<UserModuleApprovalPathDto>>.Success(userModuleApprovalPaths, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<UserModuleApprovalPathDto>>.BadRequestError(
                    $"Error while retrieving user module approval paths with user id {userId}.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            EntityType targetEntityType)
        {
            try
            {
                await _userModuleApprovalPathAssignCommand.ExecuteAsync(
                    new UserModuleApprovalPathAssignCommandModel() {
                        UserId = userId,
                        TargetEntityType = targetEntityType,
                        ApprovalPathId = approvalPathId,
                    });

                var entityResult = _userModuleApprovalPathAssignCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while assigning module approval path for user with id: {userId}.");
            }
        }

        public async Task<Response<bool>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            EntityType targetEntityType)
        {
            try
            {
                await _userModuleApprovalPathDeleteCommand.ExecuteAsync(
                    new UserModuleApprovalPathDeleteCommandModel() { 
                        UserId = userId,
                        TargetEntityType = targetEntityType,
                        ApprovalPathId = approvalPathId
                    });

                var entityResult = _userModuleApprovalPathDeleteCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while removing a module approval path for user with id: {userId}.");
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(Guid userId, EntityType targetEntityType)
        {
            try
            {
                var approvalPathDetails = await _userApprovalPathDetailsQuery
                    .GetQuery(new UserApprovalPathDetailsCriteria { UserId = userId, TargetEntityType = targetEntityType })
                    .FirstOrDefaultAsync();

                return Response<ApprovalPathDetailsDto>.Success(approvalPathDetails);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while retrieving approval path details with user id {userId} and module type {Enum.GetName(targetEntityType)}.");
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> GetUserSettingsAsync()
        {
            try
            {
                var userCoreSettings = await _userSettingQuery
                    .GetQuery(new UserCoreSettingCriteria() { UserId = UserContext.UserId })
                    .ToListAsync();
                var totalCount = _userSettingQuery.GetTotalCount();
                return Response<List<SettingCategoryDto>>.Success(userCoreSettings, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SettingCategoryDto>>.BadRequestError(
                    $"Error while retrieving user setting category list");
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateUserSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<List<SettingCategoryDto>>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                await _userSettingUpdateCommand.ExecuteAsync(new UserSettingUpdateCommandModel()
                {
                    SettingId = settingId,
                    UserId = UserContext.UserId,
                    Value = payload.Value
                });
                var entityResult = _userSettingUpdateCommand.GetResult();

                return await GetUserSettingsAsync();
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<List<SettingCategoryDto>>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SettingCategoryDto>>.BadRequestError(
                    $"Error while updating user Setting with id: {settingId}.");
            }
        }

        public async Task<Response<IdResponseDto>> ActivateUserAsync(
            Guid id)
        {
            try
            {
                await _userActiveUpdateCommand.ExecuteAsync(new BaseCriteria() { Id = id });

                var entityResult = _userActiveUpdateCommand.GetResult();

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating active status of user with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> DeactivateUserAsync(
            Guid id)
        {
            try
            {
                await _userDeactivateCommand.ExecuteAsync(new BaseCriteria() { Id = id });

                var entityResult = _userDeactivateCommand.GetResult();

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating active status of user with id: {id}.");
            }
        }

        public async Task<Response<UserStatusDto>> GetUserStatusAsync(Guid id)
        {
            try
            {
                var userStatus = await _userStatusQuery
                	.GetQuery(new UserStatusCriteria() { UserId = id })
                    .FirstOrDefaultAsync();
                if (userStatus == null)
                {
                    Logger.LogError("User status with ID: {id} is not found. Please try again.", id);
                    return Response<UserStatusDto>.NotFoundError(
                        $"User with id {id} is not found.");
                }

                return Response<UserStatusDto>.Success(userStatus);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserStatusDto>.BadRequestError(
                    $"Error while obtaining user status for user with id: {id}.");
            }
        }

        public async Task<Response<bool>> CloseUserPendingApprovalsAsync(Guid id)
        {
            try
            {
                var userStatus = await _userStatusQuery
                    .GetQuery(new UserStatusCriteria() { UserId = id })
                    .FirstOrDefaultAsync();
                if (userStatus != null)
                {
                    if (userStatus.HasOwnPendingTimeoffApprovals)
                        await _approvalService.ClosePendingApprovalHistoriesAsync(id, EntityType.Timeoff);

                    if (userStatus.HasOwnPendingTimesheetApprovals)
                        await _approvalService.ClosePendingApprovalHistoriesAsync(id, EntityType.Timesheet);
                }

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while closing pending approvals for user with id: {id}.");
            }
        }
    }
}
