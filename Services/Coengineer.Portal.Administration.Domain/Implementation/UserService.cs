using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class UserService : EntityServiceBase<AdministrationDbContext>, IUserService
    {
        private readonly IEventBus _eventBus;
        private readonly IUserContext _userContext;
        private readonly IRoleService _roleService;
        private readonly IApprovalPathService _approvalPathService;

        public UserService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus,
            IRoleService roleService,
            IApprovalPathService approvalPathService)
                : base(context, mapper)
        {
            _eventBus = eventBus;
            _roleService = roleService;
            _approvalPathService = approvalPathService;
            _userContext = UserContext.GetInstance();
        }

        public async Task<Response<List<UserDto>>> GetEntitiesAsync(
            Request<UsersCriteria> request)
        {
            request.Criteria.IncludeCompany = true;
            request.Criteria.IncludeDepartment = true;
            request.Criteria.IncludePosition = true;
            request.Criteria.IncludeRoles = true;
            request.Criteria.IncludePermissions = true;

            var queryRequest = new GetUsersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveAllError)
                };
                return Response<List<UserDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<UserDto>>(queryResult.Data);
            return Response<List<UserDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<UserDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new Request<UsersCriteria>(new UsersCriteria()
            {
                Id = id,
                IncludeCompany = true,
                IncludeDepartment = true,
                IncludePosition = true,
                IncludeRoles = true,
                IncludePermissions = true,
                IncludeSettings = true,
                SortSettings = true
            });
            var queryRequest = new GetUsersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var userDetail = queryResult.Data.FirstOrDefault();
            userDetail.UserRoles = userDetail.UserRoles
                .Take(ApiConstants.MaximumDescendantsCount)
                .ToHashSet();

            return Response<UserDetailsDto>.Success(Mapper.Map<UserDetailsDto>(userDetail));
        }

        public async Task<Response<UserDetailsDto>> CreateEntityAsync(
            UserCreateDto createEntity)
        {
            var validationErrors = ValidateProperties(createEntity);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<UserDetailsDto>.UnprocessableEntityError(error);
            }

            // Execute creation
            var createPayload = Mapper.Map<User>(createEntity);
            createPayload.Status = ActivationStatus.Inactive;

            var createRequest = new CreateEntitiesCommand<User>(DbContext, createPayload);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<UserDetailsDto>(createResult.Data.FirstOrDefault());
            var userSettingCategories = CreateDefaultUserSettings(mappedEntity.Id);
            if (!userSettingCategories.Result.Succeeded)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var mappedSettingCategories = Mapper.Map<List<SettingCategoryDto>>(
                userSettingCategories.Result.Data
                    .Select(userSettingCategory => userSettingCategory.SettingCategory)
                    .ToList());
            mappedEntity.SettingCategories = mappedSettingCategories;

            return Response<UserDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<UserDetailsDto>> UpdateEntityAsync(
            Guid id,
            UserUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<UserDetailsDto>.UnprocessableEntityError(error);
            }

            var request = new Request<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<UserDetailsDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, getResponse.Data.FirstOrDefault());
            var command = new UpdateEntitiesCommand<User>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<UserDetailsDto>(updateResponse.Data.FirstOrDefault());
            return Response<UserDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<UserDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var request = new Request<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<UserDetailsDto>.UnprocessableEntityError(error);
            }

            var command = new DeleteEntitiesCommand<User>(DbContext, getResponse.Data.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<UserDetailsDto>(deleteResponse.Data.FirstOrDefault());
            return Response<UserDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<UserIdentityDto>> GetUserIdentityByIdAsync(Guid id)
        {
            var request = new Request<UsersCriteria>(new UsersCriteria()
            {
                Id = id,
                IncludeCompany = true,
                IncludeDepartment = true,
                IncludePosition = true,
                IncludeRoles = true,
                IncludePermissions = true
            });
            var query = new GetUsersQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<UserIdentityDto>.BadRequestError(error);
            }

            var user = Mapper.Map<UserIdentityDto>(response.Data.FirstOrDefault());

            return Response<UserIdentityDto>.Success(user);
        }

        public async Task<Response<UserIdentityDto>> GetUserIdentityAsync()
        {
            // Get the user identity and return immediately once it was found
            async Task<Response<UserIdentityDto>> queryUserFunc()
            {
                var request = new Request<UsersCriteria>(new UsersCriteria()
                {
                    Email = _userContext.Email,
                    IncludeCompany = true,
                    IncludeDepartment = true,
                    IncludePosition = true,
                    IncludeRoles = true,
                    IncludePermissions = true,
                });
                var queryRequest = new GetUsersQuery(DbContext, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                return Response<UserIdentityDto>.Success(
                    Mapper.Map<UserIdentityDto>(queryResult.Data.FirstOrDefault()));
            }
            var queryResult = await queryUserFunc();
            if (queryResult.Succeeded && !Equals(queryResult.Data, null))
            {
                return queryResult;
            }

            // Create User for the first time
            var userEntity = Mapper.Map<User>(_userContext);
            var createRequest = new CreateEntitiesCommand<User>(DbContext, userEntity);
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

            // Need to manually update the user context for savechanges process.
            _userContext.UpdateUserId(createResult.Data.FirstOrDefault().Id);
            if (!Equals(createResult.Data.FirstOrDefault().CompanyId, null))
                _userContext.UpdateCompanyId((Guid)createResult.Data.FirstOrDefault().CompanyId);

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
            var createUserRoleRequest = new CreateEntitiesCommand<UserRole>(DbContext, userRole);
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
            Request<UserRolesCriteria> request)
        {
            request.Criteria.UserId = userId;
            request.Criteria.IncludeRole = true;
            request.Criteria.IncludeUser = true;

            var queryRequest = new GetUserRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<UserRoleDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<UserRoleDto>>(queryResult.Data);
            return Response<List<UserRoleDto>>.Success(
                mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId)
        {
            var userRolePayload = new UserRole()
            {
                UserId = userId,
                RoleId = roleId
            };
            var userRoleRequest = new CreateEntitiesCommand<UserRole>(DbContext, userRolePayload);
            var userRoleResult = await userRoleRequest.ExecuteAsync();
            if (userRoleResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<UserRoleDto>.BadRequestError(error);
            }

            // Need to obtain the whole user role in order for the 
            // roles to be updated on the response
            var request = new Request<UserRolesCriteria>(new UserRolesCriteria() {
                UserId = userId,
                RoleId = roleId
            });
            var queryRequest = new GetUserRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserRoleDto>.BadRequestError(error);
            }

            var userMappedEntity = Mapper.Map<UserRole, UserRoleDto>(queryResult.Data.FirstOrDefault());
            _eventBus.Publish(new UpdateApproverEvent() { UserId = userId });

            return Response<UserRoleDto>.Success(userMappedEntity);
        }

        public async Task<Response<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId)
        {
            var request = new Request<UserRolesCriteria>(new UserRolesCriteria()
            {
                UserId = userId,
                RoleId = roleId
            });
            var userRoleRequest = new GetUserRolesQuery(DbContext, request);
            var userRoleResult = await userRoleRequest.ExecuteQueryAsync();
            if (userRoleResult.Failed || userRoleResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserRoleDto>.BadRequestError(error);
            }

            // Execute entity deletion
            var requestEntity = userRoleResult.Data.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<UserRole>(DbContext, requestEntity);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, userId)
                };
                return Response<UserRoleDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<UserRole, UserRoleDto>(deleteResult.Data.FirstOrDefault());
            _eventBus.Publish(new UpdateApproverEvent() { UserId = userId });

            return Response<UserRoleDto>.Success(mappedEntity);
        }

        public async Task<Response<List<UserProjectDto>>> GetUserProjectsAsync(
            Guid userId,
            Request<UserProjectsCriteria> request)
        {
            request.Criteria.UserId = userId;
            request.Criteria.IncludeUser = true;

            var queryRequest = new GetUserProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<UserProjectDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<UserProjectDto>>(queryResult.Data);
            return Response<List<UserProjectDto>>.Success(
                mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId)
        {
            // Create the user project item
            var userProject = new UserProject()
            {
                UserId = userId,
                ProjectId = projectId
            };
            var userProjectRequest = new CreateEntitiesCommand<UserProject>(DbContext, userProject);
            var userProjectResult = await userProjectRequest.ExecuteAsync();
            if (userProjectResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<UserProjectDto>.BadRequestError(error);
            }

            // Need to obtain the whole user project in order for the 
            // roles to be updated on the response
            var request = new Request<UserProjectsCriteria>(new UserProjectsCriteria()
            {
                UserId = userId,
                ProjectId = projectId,
                IncludeUser = true
            });
            var queryRequest = new GetUserProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserProjectDto>.BadRequestError(error);
            }

            var queryUserProject = queryResult.Data.FirstOrDefault();
            var userMappedEntity = Mapper.Map<UserProject, UserProjectDto>(queryUserProject);
            return Response<UserProjectDto>.Success(userMappedEntity);
        }

        public async Task<Response<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId)
        {
            var request = new Request<UserProjectsCriteria>(new UserProjectsCriteria() {
                UserId = userId,
                ProjectId = projectId
            });
            var userProjectRequest = new GetUserProjectsQuery(DbContext, request);
            var userProjectResult = await userProjectRequest.ExecuteQueryAsync();
            if (userProjectResult.Failed || userProjectResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserProjectDto>.BadRequestError(error);
            }

            // Execute entity deletion
            var userProject = userProjectResult.Data.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<UserProject>(DbContext, userProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, userId)
                };
                return Response<UserProjectDto>.BadRequestError(error);
            }

            var userMappedEntity = Mapper.Map<UserProject, UserProjectDto>(deleteResult.Data.FirstOrDefault());
            return Response<UserProjectDto>.Success(userMappedEntity);
        }

        public async Task<Response<List<UserModuleApprovalPathDto>>> GetUserModuleApprovalPathsAsync(
            Guid userId,
            Request<UserModuleApprovalPathsCriteria> request)
        {
            request.Criteria.UserId = userId;
            request.Criteria.IncludeUser = true;
            request.Criteria.IncludeApprovalPath = true;
            request.Criteria.IncludeModule = true;

            var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<UserModuleApprovalPathDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<UserModuleApprovalPathDto>>(queryResult.Data);
            return Response<List<UserModuleApprovalPathDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            // Create the user module approval item
            var commandEntity = new UserModuleApprovalPath()
            {
                UserId = userId,
                ModuleId = moduleId,
                ApprovalPathId = approvalPathId
            };
            var commandRequest = new CreateEntitiesCommand<UserModuleApprovalPath>(DbContext, commandEntity);
            var commandResult = await commandRequest.ExecuteAsync();
            if (commandResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<UserModuleApprovalPathDto>.BadRequestError(error);
            }

            // Need to obtain the whole entity details in order for the 
            // roles to be updated on the response
            var request = new Request<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria()
            {
                UserId = userId,
                IncludeUser = true,
                IncludeModule = true,
                IncludeApprovalPath = true
            });
            var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserModuleApprovalPathDto>.BadRequestError(error);
            }

            var userMappedEntity = Mapper.Map<UserModuleApprovalPath, UserModuleApprovalPathDto>(
                queryResult.Data.FirstOrDefault());
            return Response<UserModuleApprovalPathDto>.Success(userMappedEntity);
        }

        public async Task<Response<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            var request = new Request<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria()
            {
                UserId = userId,
                ModuleId = moduleId,
                ApprovalPathIds = new List<Guid>() { approvalPathId },
                IncludeUser = true,
                IncludeApprovalPath = true,
                IncludeModule = true
            });
            var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<UserModuleApprovalPathDto>.BadRequestError(error);
            }

            // Execute entity deletion
            var deleteRequest = new DeleteEntitiesCommand<UserModuleApprovalPath>(DbContext,
                queryResult.Data?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, userId)
                };
                return Response<UserModuleApprovalPathDto>.BadRequestError(error);
            }

            var userMappedEntity = Mapper.Map<UserModuleApprovalPath, UserModuleApprovalPathDto>(
                queryResult.Data?.FirstOrDefault());
            return Response<UserModuleApprovalPathDto>.Success(userMappedEntity);
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(Guid id, Guid moduleId)
        {
            var request = new Request<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria() {
                UserId = id,
                ModuleId = moduleId
            });
            var userModuleApprovalPathQuery = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var userModuleApprovalPathResponse = await userModuleApprovalPathQuery.ExecuteQueryAsync();
            if (userModuleApprovalPathResponse.Failed || userModuleApprovalPathResponse.Data.IsNullOrEmpty())
            {
                return Response<ApprovalPathDetailsDto>.Success(null);
            }

            var approvalPathId = userModuleApprovalPathResponse.Data.FirstOrDefault().ApprovalPathId;
            var pathRequest = new Request<ApprovalPathsCriteria>(new ApprovalPathsCriteria() {
                Id = approvalPathId,
                IncludeApprovalPathItems = true,
                SortApprovalItems = true
            });
            var approverQuery = new GetApprovalPathsQuery(DbContext, pathRequest);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<ApprovalPathDetailsDto>.BadRequestError(error);
            }
            if (approverResult.Data == null)
            {
                return Response<ApprovalPathDetailsDto>.Success(null);
            }

            var approvalPath = approverResult.Data.FirstOrDefault();
            return Response<ApprovalPathDetailsDto>.Success(Mapper.Map<ApprovalPathDetailsDto>(approvalPath));
        }

        public async Task<Response<List<SettingCategoryDto>>> GetUserSettingsAsync(
            Guid id,
            Request<UserSettingsCriteria> request)
        {
            request.Criteria.UserId = id;
            request.Criteria.SortSettings = true;

            var query = new GetUserSettingCatalogsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<SettingCategoryDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<SettingCategoryDto>>(response.Data);
            return Response<List<SettingCategoryDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateUserSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload)
        {
            var request = new Request<UsersCriteria>(new UsersCriteria() { Id = id, IncludeSettings = true });
            var query = new GetUsersQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<SettingCategoryDto>>.BadRequestError(error);
            }

            if (response.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<List<SettingCategoryDto>>.UnprocessableEntityError(error);
            }

            var user = response.Data.FirstOrDefault();
            foreach (var userSetting in user.UserSettingCategories)
                userSetting.SettingCategory = null;

            var deleteCommand = new DeleteEntitiesCommand<UserSettingCategory>(DbContext, user.UserSettingCategories.ToArray());
            var deleteResponse = await deleteCommand.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<List<SettingCategoryDto>>.BadRequestError(error);
            }

            var categoryOrder = 0;
            var settingCategories = new List<SettingCategoryDto>();
            foreach (var settingCategory in payload.SettingCategories)
            {
                var entity = Mapper.Map<SettingCategory>(settingCategory);

                entity.DisplayOrder = ++categoryOrder;
                var settingOrder = 0;
                foreach (var setting in entity.Settings)
                    setting.DisplayOrder = ++settingOrder;

                var userSettingCategory = new UserSettingCategory() { SettingCategory = entity, UserId = id };
                var createCommand = new CreateEntitiesCommand<UserSettingCategory>(DbContext, userSettingCategory);
                var createResponse = await createCommand.ExecuteAsync();
                if (createResponse.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = createResponse.ErrorMessage
                    };
                    return Response<List<SettingCategoryDto>>.BadRequestError(error);
                }

                var categories = createResponse.Data.Select(userSettingCategory => userSettingCategory.SettingCategory);
                var entities = Mapper.Map<List<SettingCategoryDto>>(categories);
                settingCategories.AddRange(entities);
            }

            return Response<List<SettingCategoryDto>>.Success(settingCategories, settingCategories.Count);
        }

        public async Task<Response<UserDetailsDto>> ActivateUserAsync(
            Guid id)
        {
            var request = new Request<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }
            if (queryResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<UserDetailsDto>.UnprocessableEntityError(error);
            }

            var entity = queryResponse.Data.FirstOrDefault();
            entity.Status = ActivationStatus.Active;

            var command = new UpdateEntitiesCommand<User>(DbContext, entity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var updatedEntity = Mapper.Map<UserDetailsDto>(commandResponse.Data.FirstOrDefault());
            return Response<UserDetailsDto>.Success(updatedEntity);
        }

        public async Task<Response<UserDetailsDto>> DeactivateUserAsync(
            Guid id)
        {
            var request = new Request<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }
            if (queryResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<UserDetailsDto>.UnprocessableEntityError(error);
            }

            var approverRequest = new Request<ApproversCriteria>(new ApproversCriteria()
            {
                UserId = id
            });
            var approverQuery = new GetApproversQuery(DbContext, approverRequest);
            var approverResponse = await approverQuery.ExecuteQueryAsync();
            if (!approverResponse.Failed && !approverResponse.Data.IsNullOrEmpty())
            {
                var approverId = approverResponse.Data.FirstOrDefault().Id;
                var approvalPaths = await _approvalPathService.GetEntitiesByApproverAsync(approverId);
                foreach (var approvalPath in approvalPaths.Data)
                {
                    var approvalPathItem = approvalPath.ApprovalPathItems
                        .FirstOrDefault(item => item.ApproverId == approverId);
                    await _approvalPathService.DeactivateApprovalPathItemAsync(approvalPath.Id, approvalPathItem.Id);
                }
            }

            var entity = queryResponse.Data.FirstOrDefault();
            entity.Status = ActivationStatus.Inactive;

            var command = new UpdateEntitiesCommand<User>(DbContext, entity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return Response<UserDetailsDto>.BadRequestError(error);
            }

            var updatedEntity = Mapper.Map<UserDetailsDto>(commandResponse.Data.FirstOrDefault());
            return Response<UserDetailsDto>.Success(updatedEntity);
        }

        private async Task<Response<List<UserSettingCategory>>> CreateDefaultUserSettings(Guid userId)
        {
            var userSettingCategory = new UserSettingCategory()
            {
                UserId = userId,
                SettingCategory = new SettingCategory()
                {
                    DisplayOrder = 1,
                    Name = "Email Notification",
                    Description = "Settings to turn on or off email notifications",
                    Settings = new List<Setting>()
                    {
                        new Setting()
                        {
                            DisplayOrder = 1,
                            Code = SettingConstants.UserTimesheetEmailNotification,
                            Name = "Timesheet Notification",
                            Description = "Receive notification on your registered email when timesheet is overdued",
                            Type = DataType.Boolean,
                            Value = true.ToString()
                        },
                        new Setting()
                        {
                            DisplayOrder = 2,
                            Code = SettingConstants.UserTimeoffEmailNotification,
                            Name = "Timeoff Notification",
                            Description = "Receive notification on your registered email when timeoff is approved/rejected",
                            Type = DataType.Boolean,
                            Value = true.ToString()
                        }
                    }
                }
            };

            var command = new CreateEntitiesCommand<UserSettingCategory>(DbContext, userSettingCategory);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<UserSettingCategory>>.BadRequestError(error);
            }

            var entities = response.Data.ToList();
            return Response<List<UserSettingCategory>>.Success(entities, response.TotalCount);
        }
    }
}
