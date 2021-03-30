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
        private readonly IApproverService _approverService;
        private readonly IApprovalPathService _approvalPathService;

        public UserService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus,
            IRoleService roleService,
            IApproverService approverService,
            IApprovalPathService approvalPathService)
                : base(context, mapper)
        {
            _eventBus = eventBus;
            _roleService = roleService;
            _approverService = approverService;
            _approvalPathService = approvalPathService;
            _userContext = UserContext.GetInstance();
        }

        public async Task<ServiceCollectionResponse<UserDto>> GetEntitiesAsync(
            DbRequest<UsersCriteria> request)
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveAllError)
                };
                return ResponseCollectionError<UserDto>(error);
            }

            var mappedEntities = Mapper.Map<List<UserDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<UsersCriteria>(new UsersCriteria()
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
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var userDetail = queryResult.Result.FirstOrDefault();
            userDetail.UserRoles = userDetail.UserRoles
                .Take(ApiConstants.MaximumDescendantsCount)
                .ToHashSet();

            return ResponseEntity(Mapper.Map<UserDetailsDto>(userDetail));
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> CreateEntityAsync(
            UserCreateDto createEntity)
        {
            var validationErrors = ValidateProperties(createEntity);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<UserDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Execute creation
            var createPayload = Mapper.Map<User>(createEntity);
            createPayload.Status = ActivationStatus.Inactive;

            var createRequest = new CreateEntitiesCommand<User>(DbContext, createPayload);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<UserDetailsDto>(createResult.Result.FirstOrDefault());
            var userSettingCategories = CreateDefaultUserSettings(mappedEntity.Id);
            if (!userSettingCategories.Result.IsSuccessful)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var mappedSettingCategories = Mapper.Map<List<SettingCategoryDto>>(
                userSettingCategories.Result.Data
                    .Select(userSettingCategory => userSettingCategory.SettingCategory)
                    .ToList());
            mappedEntity.SettingCategories = mappedSettingCategories;

            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> UpdateEntityAsync(
            Guid id,
            UserUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<UserDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var request = new DbRequest<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<UserDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, getResponse.Result.FirstOrDefault());
            var command = new UpdateEntitiesCommand<User>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<UserDetailsDto>(updateResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var request = new DbRequest<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<UserDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var command = new DeleteEntitiesCommand<User>(DbContext, getResponse.Result.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<UserDetailsDto>(deleteResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityByIdAsync(Guid id)
        {
            var request = new DbRequest<UsersCriteria>(new UsersCriteria()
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<UserIdentityDto>(error);
            }

            var user = Mapper.Map<UserIdentityDto>(response.Result.FirstOrDefault());

            return ResponseEntity(user);
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            // Get the user identity and return immediately once it was found
            async Task<ServiceEntityResponse<UserIdentityDto>> queryUserFunc()
            {
                var request = new DbRequest<UsersCriteria>(new UsersCriteria()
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
                return ResponseEntity(Mapper.Map<UserIdentityDto>(queryResult.Result.FirstOrDefault()));
            }
            var queryResult = await queryUserFunc();
            if (queryResult.IsSuccessful && !Equals(queryResult.Data, null))
            {
                return queryResult;
            }

            // Create User for the first time
            var userEntity = Mapper.Map<User>(_userContext);
            var createRequest = new CreateEntitiesCommand<User>(DbContext, userEntity);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return ResponseEntityError<UserIdentityDto>(error);
            }

            // Need to manually update the user context for savechanges process.
            _userContext.UpdateUserId(createResult.Result.FirstOrDefault().Id);
            if (!Equals(createResult.Result.FirstOrDefault().CompanyId, null))
                _userContext.UpdateCompanyId((Guid)createResult.Result.FirstOrDefault().CompanyId);

            // Create UserRole Permission Relationship
            var queryRole = await _roleService.GetRoleByNameAsync(RolePermissionConstants.RoleInternalUser);
            if (!queryRole.IsSuccessful || Equals(queryRole.Data, null))
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserIdentityDto>(error);
            }

            var userRole = new UserRole()
            {
                UserId = createResult.Result.FirstOrDefault().Id,
                RoleId = queryRole.Data.Id
            };
            var createUserRoleRequest = new CreateEntitiesCommand<UserRole>(DbContext, userRole);
            var createUserRoleResult = await createUserRoleRequest.ExecuteAsync();
            if (createUserRoleResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createUserRoleResult.ErrorMessage
                };
                return ResponseEntityError<UserIdentityDto>(error);
            }

            // Reprocess query to get the latest content including all the required permissions
            return await queryUserFunc();
        }

        public async Task<ServiceCollectionResponse<UserRoleDto>> GetUserRolesAsync(
            Guid userId,
            DbRequest<UserRolesCriteria> request)
        {
            request.Criteria.UserId = userId;
            request.Criteria.IncludeRole = true;
            request.Criteria.IncludeUser = true;

            var queryRequest = new GetUserRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<UserRoleDto>(error);
            }

            var mappedEntities = Mapper.Map<List<UserRoleDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId)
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return ResponseEntityError<UserRoleDto>(error);
            }

            // Need to obtain the whole user role in order for the 
            // roles to be updated on the response
            var request = new DbRequest<UserRolesCriteria>(new UserRolesCriteria() {
                UserId = userId,
                RoleId = roleId
            });
            var queryRequest = new GetUserRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserRoleDto>(error);
            }

            var userMappedEntity = Mapper.Map<UserRole, UserRoleDto>(queryResult.Result.FirstOrDefault());
            _eventBus.Publish(new UpdateApproverEvent() { UserId = userId });

            return ResponseEntity(userMappedEntity);
        }

        public async Task<ServiceEntityResponse<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId)
        {
            var request = new DbRequest<UserRolesCriteria>(new UserRolesCriteria()
            {
                UserId = userId,
                RoleId = roleId
            });
            var userRoleRequest = new GetUserRolesQuery(DbContext, request);
            var userRoleResult = await userRoleRequest.ExecuteQueryAsync();
            if (userRoleResult.Failed || userRoleResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserRoleDto>(error);
            }

            // Execute entity deletion
            var requestEntity = userRoleResult.Result.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<UserRole>(DbContext, requestEntity);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, userId)
                };
                return ResponseEntityError<UserRoleDto>(error);
            }

            var mappedEntity = Mapper.Map<UserRole, UserRoleDto>(deleteResult.Result.FirstOrDefault());
            _eventBus.Publish(new UpdateApproverEvent() { UserId = userId });

            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceCollectionResponse<UserProjectDto>> GetUserProjectsAsync(
            Guid userId,
            DbRequest<UserProjectsCriteria> request)
        {
            request.Criteria.UserId = userId;
            request.Criteria.IncludeUser = true;

            var queryRequest = new GetUserProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<UserProjectDto>(error);
            }

            var mappedEntities = Mapper.Map<List<UserProjectDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId)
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return ResponseEntityError<UserProjectDto>(error);
            }

            // Need to obtain the whole user project in order for the 
            // roles to be updated on the response
            var request = new DbRequest<UserProjectsCriteria>(new UserProjectsCriteria()
            {
                UserId = userId,
                ProjectId = projectId,
                IncludeUser = true
            });
            var queryRequest = new GetUserProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserProjectDto>(error);
            }

            var queryUserProject = queryResult.Result.FirstOrDefault();
            var userMappedEntity = Mapper.Map<UserProject, UserProjectDto>(queryUserProject);
            return ResponseEntity(userMappedEntity);
        }

        public async Task<ServiceEntityResponse<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId)
        {
            var request = new DbRequest<UserProjectsCriteria>(new UserProjectsCriteria() {
                UserId = userId,
                ProjectId = projectId
            });
            var userProjectRequest = new GetUserProjectsQuery(DbContext, request);
            var userProjectResult = await userProjectRequest.ExecuteQueryAsync();
            if (userProjectResult.Failed || userProjectResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserProjectDto>(error);
            }

            // Execute entity deletion
            var userProject = userProjectResult.Result.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<UserProject>(DbContext, userProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, userId)
                };
                return ResponseEntityError<UserProjectDto>(error);
            }

            var userMappedEntity = Mapper.Map<UserProject, UserProjectDto>(deleteResult.Result.FirstOrDefault());
            return ResponseEntity(userMappedEntity);
        }

        public async Task<ServiceCollectionResponse<UserModuleApprovalPathDto>> GetUserModuleApprovalPathsAsync(
            Guid userId,
            DbRequest<UserModuleApprovalPathsCriteria> request)
        {
            request.Criteria.UserId = userId;
            request.Criteria.IncludeUser = true;
            request.Criteria.IncludeApprovalPath = true;
            request.Criteria.IncludeModule = true;

            var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<UserModuleApprovalPathDto>(error);
            }

            var mappedEntities = Mapper.Map<List<UserModuleApprovalPathDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return ResponseEntityError<UserModuleApprovalPathDto>(error);
            }

            // Need to obtain the whole entity details in order for the 
            // roles to be updated on the response
            var request = new DbRequest<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria()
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserModuleApprovalPathDto>(error);
            }

            var userMappedEntity = Mapper.Map<UserModuleApprovalPath, UserModuleApprovalPathDto>(
                queryResult.Result.FirstOrDefault());
            return ResponseEntity(userMappedEntity);
        }

        public async Task<ServiceEntityResponse<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            var request = new DbRequest<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria()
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<UserModuleApprovalPathDto>(error);
            }

            // Execute entity deletion
            var deleteRequest = new DeleteEntitiesCommand<UserModuleApprovalPath>(DbContext,
                queryResult.Result?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, userId)
                };
                return ResponseEntityError<UserModuleApprovalPathDto>(error);
            }

            var userMappedEntity = Mapper.Map<UserModuleApprovalPath, UserModuleApprovalPathDto>(
                queryResult.Result?.FirstOrDefault());
            return ResponseEntity(userMappedEntity);
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(Guid id, Guid moduleId)
        {
            var request = new DbRequest<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria() {
                UserId = id,
                ModuleId = moduleId
            });
            var userModuleApprovalPathQuery = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var userModuleApprovalPathResponse = await userModuleApprovalPathQuery.ExecuteQueryAsync();
            if (userModuleApprovalPathResponse.Failed || userModuleApprovalPathResponse.Result.IsNullOrEmpty())
                return ResponseEntity<ApprovalPathDetailsDto>(null);

            var approvalPathId = userModuleApprovalPathResponse.Result.FirstOrDefault().ApprovalPathId;
            var pathRequest = new DbRequest<ApprovalPathsCriteria>(new ApprovalPathsCriteria() {
                Id = approvalPathId,
                IncludeApprovalPathItems = true,
                SortApprovalItems = true
            });
            var approverQuery = new GetApprovalPathsQuery(DbContext, pathRequest);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }
            if (approverResult.Result == null)
                return ResponseEntity<ApprovalPathDetailsDto>(null);

            var approvalPath = approverResult.Result.FirstOrDefault();
            return ResponseEntity(Mapper.Map<ApprovalPathDetailsDto>(approvalPath));
        }

        public async Task<ServiceCollectionResponse<SettingCategoryDto>> GetUserSettingsAsync(
            Guid id,
            DbRequest<UserSettingsCriteria> request)
        {
            request.Criteria.UserId = id;
            request.Criteria.SortSettings = true;

            var query = new GetUserSettingCatalogsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<SettingCategoryDto>(error);
            }

            var mappedEntities = Mapper.Map<List<SettingCategoryDto>>(response.Result);
            return ResponseCollection(mappedEntities, response.TotalCount);
        }

        public async Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateUserSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload)
        {
            var request = new DbRequest<UsersCriteria>(new UsersCriteria() { Id = id, IncludeSettings = true });
            var query = new GetUsersQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<SettingCategoryDto>(error);
            }

            if (response.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntities<SettingCategoryDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var user = response.Result.FirstOrDefault();
            foreach (var userSetting in user.UserSettingCategories)
                userSetting.SettingCategory = null;

            var deleteCommand = new DeleteEntitiesCommand<UserSettingCategory>(DbContext, user.UserSettingCategories.ToArray());
            var deleteResponse = await deleteCommand.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return ResponseCollectionError<SettingCategoryDto>(error);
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
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = createResponse.ErrorMessage
                    };
                    return ResponseCollectionError<SettingCategoryDto>(error);
                }

                var categories = createResponse.Result.Select(userSettingCategory => userSettingCategory.SettingCategory);
                var entities = Mapper.Map<List<SettingCategoryDto>>(categories);
                settingCategories.AddRange(entities);
            }

            return ResponseCollection(settingCategories, settingCategories.Count);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> ActivateUserAsync(
            Guid id)
        {
            var request = new DbRequest<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }
            if (queryResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<UserDetailsDto>(
                    CoreResource.UnprocessableEntityError);
            }

            var entity = queryResponse.Result.FirstOrDefault();
            entity.Status = ActivationStatus.Active;

            var command = new UpdateEntitiesCommand<User>(DbContext, entity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var updatedEntity = Mapper.Map<UserDetailsDto>(commandResponse.Result.FirstOrDefault());
            return ResponseEntity(updatedEntity);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> DeactivateUserAsync(
            Guid id)
        {
            var request = new DbRequest<UsersCriteria>(new UsersCriteria() { Id = id });
            var query = new GetUsersQuery(DbContext, request);
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }
            if (queryResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<UserDetailsDto>(
                    CoreResource.UnprocessableEntityError);
            }

            var approverRequest = new DbRequest<ApproversCriteria>(new ApproversCriteria()
            {
                UserId = id
            });
            var approverQuery = new GetApproversQuery(DbContext, approverRequest);
            var approverResponse = await approverQuery.ExecuteQueryAsync();
            if (!approverResponse.Failed && !approverResponse.Result.IsNullOrEmpty())
            {
                var approverId = approverResponse.Result.FirstOrDefault().Id;
                var approvalPaths = await _approvalPathService.GetEntitiesByApproverAsync(approverId);
                foreach (var approvalPath in approvalPaths.Data)
                {
                    var approvalPathItem = approvalPath.ApprovalPathItems
                        .FirstOrDefault(item => item.ApproverId == approverId);
                    await _approvalPathService.DeactivateApprovalPathItemAsync(approvalPath.Id, approvalPathItem.Id);
                }
            }

            var entity = queryResponse.Result.FirstOrDefault();
            entity.Status = ActivationStatus.Inactive;

            var command = new UpdateEntitiesCommand<User>(DbContext, entity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }

            var updatedEntity = Mapper.Map<UserDetailsDto>(commandResponse.Result.FirstOrDefault());
            return ResponseEntity(updatedEntity);
        }

        private async Task<ServiceCollectionResponse<UserSettingCategory>> CreateDefaultUserSettings(Guid userId)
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<UserSettingCategory>(error);
            }

            var entities = response.Result.ToList();
            return ResponseCollection(entities, response.TotalCount);
        }
    }
}
