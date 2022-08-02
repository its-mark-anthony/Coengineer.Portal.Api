using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
        private readonly IRoleService _roleService;

        private readonly IUserListQuery _userQuery;
        private readonly IUserDetailsQuery _userDetailsQuery;
        private readonly IUserIdentityQuery _userIdentityQuery;
        private readonly IUserRoleQuery _userRoleQuery;
        private readonly IUserProjectQuery _userProjectQuery;
        private readonly IUserModuleApprovalPathQuery _userModuleApprovalPathQuery;
        private readonly IUserApprovalPathDetailsQuery _userApprovalPathDetailsQuery;
        private readonly IUserSettingQuery _userSettingQuery;

        private readonly IUserCreateCommand _userCreateCommand;
        private readonly IUserUpdateCommand _userUpdateCommand;
        private readonly IUserDeleteCommand _userDeleteCommand;
        private readonly IUserActivateCommand _userActiveUpdateCommand;
        private readonly IUserDeactivateCommand _userDeactivateCommand;
        private readonly IUserRoleAssignCommand _userRoleAssignCommand;
        private readonly IUserRoleDeleteCommand _userRoleDeleteCommand;
        private readonly IUserProjectAssignCommand _userProjectAssignCommand;
        private readonly IUserProjectDeleteCommand _userProjectDeleteCommand;
        private readonly IUserModuleApprovalPathAssignCommand _userModuleApprovalPathAssignCommand;
        private readonly IUserModuleApprovalPathDeleteCommand _userModuleApprovalPathDeleteCommand;
        private readonly IUserSettingUpdateCommand _userSettingUpdateCommand;

        public UserService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<UserService> logger,

            IUserListQuery userQuery,
            IUserDetailsQuery userDetailsQuery,
            IUserIdentityQuery userIdentityQuery,
            IUserRoleQuery userRoleQuery,
            IUserProjectQuery userProjectQuery,
            IUserModuleApprovalPathQuery userModuleApprovalPathQuery,
            IUserApprovalPathDetailsQuery userApprovalPathDetailsQuery,
            IUserSettingQuery userSettingQuery,

            IUserCreateCommand userCreateCommand,
            IUserUpdateCommand userUpdateCommand,
            IUserDeleteCommand userDeleteCommand,
            IUserActivateCommand userActiveUpdateCommand,
            IUserDeactivateCommand userDeactivateCommand,
            IUserRoleAssignCommand userRoleAssignCommand,
            IUserRoleDeleteCommand userRoleDeleteCommand,
            IUserProjectAssignCommand userProjectAssignCommand,
            IUserProjectDeleteCommand userProjectDeleteCommand,
            IUserModuleApprovalPathAssignCommand userModuleApprovalPathAssignCommand,
            IUserModuleApprovalPathDeleteCommand userModuleApprovalPathDeleteCommand,
            IUserSettingUpdateCommand userSettingUpdateCommand,

            IEventBus eventBus,
            IRoleService roleService)
            : base(context, context.UserContext, mapper, logger)
        {
            _userQuery = userQuery;
            _userDetailsQuery = userDetailsQuery;
            _userIdentityQuery = userIdentityQuery;
            _userRoleQuery = userRoleQuery; 
            _userProjectQuery = userProjectQuery;
            _userModuleApprovalPathQuery = userModuleApprovalPathQuery;
            _userApprovalPathDetailsQuery = userApprovalPathDetailsQuery;
            _userSettingQuery = userSettingQuery;

            _userCreateCommand = userCreateCommand;
            _userUpdateCommand = userUpdateCommand;
            _userDeleteCommand = userDeleteCommand;
            _userActiveUpdateCommand = userActiveUpdateCommand;
            _userDeactivateCommand = userDeactivateCommand;
            _userRoleAssignCommand = userRoleAssignCommand;
            _userRoleDeleteCommand = userRoleDeleteCommand;
            _userProjectAssignCommand = userProjectAssignCommand;
            _userProjectDeleteCommand = userProjectDeleteCommand;
            _userModuleApprovalPathAssignCommand = userModuleApprovalPathAssignCommand;
            _userModuleApprovalPathDeleteCommand = userModuleApprovalPathDeleteCommand;
            _userSettingUpdateCommand = userSettingUpdateCommand;

            _eventBus = eventBus;
            _roleService = roleService;
        }

        public async Task<Response<List<UserDto>>> GetUsersAsync(
            UsersCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<UserListCriteria>(criteria);
                var userList = await Task.Run(() => _userQuery
                    .GetQuery(listCriteria)
                    .ToList());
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
                var userDetail = await Task.Run(() => _userIdentityQuery
                    .GetQuery(new BaseCriteria() { Id = id })
                    .FirstOrDefault());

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
            // Get the user identity and return immediately once it was found
            async Task<Response<UserIdentityDto>> queryUserFunc()
            {
                var queryRequest = new GetUserIdentityQuery(DbContext, UserContext.Email);
                var queryResult = await queryRequest
                    .TrimSecurity(SecurityChainBit.Company)
                    .ExecuteQueryAsync();

                var userInfo = queryResult.Data?.FirstOrDefault();
                var userContext = Mapper.Map(userInfo, UserContext);
                var userIdentity = Mapper.Map<UserIdentityDto>(userContext);
                return Response<UserIdentityDto>.Success(userIdentity);
            }
            var queryResult = await queryUserFunc();
            if (queryResult.Succeeded && !Equals(queryResult.Data, null))
            {
                return queryResult;
            }

            // Create User for the first time
            var userEntity = Mapper.Map<User>(UserContext);
            var createRequest = new CreateEntitiesCommand<User>(
                DbContext, userEntity);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return Response<UserIdentityDto>.BadRequestError(error);
            }

            // TODO(apascual): Check this out, is saving applying the Request Header?
            // Need to manually update the user context for savechanges process.
            //_userContext.UpdateUserId(createResult.Data.FirstOrDefault().Id);
            //if (!Equals(createResult.Data.FirstOrDefault().CompanyId, null))
            //    _userContext.UpdateCompanyId((Guid)createResult.Data.FirstOrDefault().CompanyId);

            // Create UserRole Permission Relationship
            var queryRole = await _roleService.GetRoleByNameAsync(RolePermissionConstants.RoleInternalUser);
            if (!queryRole.Succeeded || Equals(queryRole.Data, null))
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserIdentityDto>.BadRequestError(error);
            }

            var userRole = new UserRole()
            {
                UserId = createResult.Data.FirstOrDefault().Id,
                RoleId = queryRole.Data.Id
            };
            var createUserRoleRequest = new CreateEntitiesCommand<UserRole>(
                DbContext, userRole);
            var createUserRoleResult = await createUserRoleRequest.ExecuteAsync();
            if (createUserRoleResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createUserRoleResult.ErrorMessage
                };
                return Response<UserIdentityDto>.BadRequestError(error);
            }

            // Reprocess query to get the latest content including all the required permissions
            return await queryUserFunc();
        }

        public async Task<Response<List<UserRoleDto>>> GetUserRolesAsync(
            Guid userId,
            UserRolesCriteriaDto criteria)
        {
            try
            {
                criteria.UserId = userId;
                var listCriteria = Mapper.Map<UserRoleCriteria>(criteria);
                var userRoles = await Task.Run(() => _userRoleQuery
                    .GetQuery(listCriteria)
                    .ToList());
                var totalCount = _userRoleQuery.GetTotalCount(); 

                return Response<List<UserRoleDto>>.Success(userRoles, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<UserRoleDto>>.BadRequestError(
                    $"Error while retrieving user roles with user id {userId}.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                await _userRoleAssignCommand.ExecuteAsync(
                    new UserRoleAssignCommandModel() { UserId = userId, RoleId = roleId });

                var entityResult = _userRoleAssignCommand.GetResult();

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

        public async Task<Response<bool>> DeleteUserRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                await _userRoleDeleteCommand.ExecuteAsync(
                    new UserRoleDeleteCommandModel() { UserId = userId, RoleId = roleId });

                _eventBus.Publish(new UpdateApproverEvent() { UserId = userId });

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while removing a role for user with id: {userId}.");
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
                var userProjects = await Task.Run(() => _userProjectQuery
                    .GetQuery(listCriteria)
                    .ToList());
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
                var userModuleApprovalPaths = await Task.Run(() => _userModuleApprovalPathQuery
                    .GetQuery(listCriteria)
                    .ToList());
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
            EntityType moduleCode)
        {
            try
            {
                await _userModuleApprovalPathAssignCommand.ExecuteAsync(
                    new UserModuleApprovalPathAssignCommandModel() {
                        UserId = userId,
                        ModuleCode = moduleCode,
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
            EntityType moduleCode)
        {
            try
            {
                await _userModuleApprovalPathDeleteCommand.ExecuteAsync(
                    new UserModuleApprovalPathDeleteCommandModel() { 
                        UserId = userId,
                        ModuleCode = moduleCode,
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

        public async Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(Guid userId, EntityType moduleCode)
        {
            try
            {
                var approvalPathDetails = await Task.Run(() => _userApprovalPathDetailsQuery
                    .GetQuery(new UserApprovalPathDetailsCriteria { UserId = userId, ModuleCode = moduleCode })
                    .FirstOrDefault());

                if (approvalPathDetails == null)
                    return Response<ApprovalPathDetailsDto>.Success(null);

                return Response<ApprovalPathDetailsDto>.Success(approvalPathDetails);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ApprovalPathDetailsDto>.BadRequestError(
                    $"Error while retrieving approval path details with user id {userId} and module type {Enum.GetName(moduleCode)}.");
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> GetUserSettingsAsync()
        {
            try
            {
                var userCoreSettings = await Task.Run(() => _userSettingQuery
                    .GetQuery(new UserCoreSettingCriteria() { UserId = UserContext.UserId }).ToList());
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
    }
}
