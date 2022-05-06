using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
        private readonly IApprovalPathService _approvalPathService;
        private readonly IApprovalService _approvalService;

        public UserService(
            AdministrationDbContext context,
            IMapper mapper,

            IEventBus eventBus,
            IRoleService roleService,
            IApprovalPathService approvalPathService,
            IApprovalService approvalService)
            : base(context, context.UserContext, mapper)
        {
            _eventBus = eventBus;
            _roleService = roleService;
            _approvalPathService = approvalPathService;
            _approvalService = approvalService;
        }

        public async Task<Response<List<UserDto>>> GetUsersAsync(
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

        public async Task<Response<UserDetailsDto>> GetUserAsync(Guid id)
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

        public async Task<Response<UserDetailsDto>> CreateUserAsync(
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
            createPayload.IsActive = false;

            var createRequest = new CreateEntitiesCommand<User>(
                DbContext, createPayload);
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
            await CreateUserSettingsAsync(mappedEntity.Id);

            return Response<UserDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<UserDetailsDto>> UpdateUserAsync(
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

            return await UpdateEntityAsync<
                User,
                UserUpdateDto,
                UsersCriteria,
                UserDetailsDto>(id, updatePayload);
        }

        public async Task<Response<UserDetailsDto>> DeleteEntityAsync(Guid id)
        {
            return await DeleteEntityAsync<
                User,
                UserDetailsDto>(id);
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
            var userRoleRequest = new CreateEntitiesCommand<UserRole>(
                DbContext, userRolePayload);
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

        public async Task<Response<List<UserProjectDto>>> GetAllUserProjectsAsync(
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
            var userProjectRequest = new CreateEntitiesCommand<UserProject>(
                DbContext, userProject);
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
            var commandRequest = new CreateEntitiesCommand<UserModuleApprovalPath>(
                DbContext, commandEntity);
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
                UserId = userId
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
                ApprovalPathIds = new List<Guid>() { approvalPathId }
            });
            var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<UserModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            var moduleCode = queryResult.Data?.FirstOrDefault().Module.Code;

            // Execute entity deletion
            var deleteRequest = new DeleteEntitiesCommand<UserModuleApprovalPath>(DbContext,
                queryResult.Data?.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<UserModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(CoreResource.DeleteEntityError, userId));
            }

           // Close Pending Approval(Waiting for Approval) records based on the module removed.
           var queryClosePending = await _approvalService.ClosePendingApprovalHistories(userId,
                moduleCode.Value);
            if (queryClosePending.Failed)
            {
                return Response<UserModuleApprovalPathDto>.DatabaseRequestError(
                    Resource.GetString(queryClosePending.Errors?.FirstOrDefault().Message));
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
                IncludeApprovalPathItems = true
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

        public async Task<Response<List<SettingCategoryDto>>> GetUserSettingsAsync()
        {
            var userId = UserContext.UserId;
            var userSettingQuery = new GetUserSettingsQuery(
                DbContext,
                new Request<UserSettingsCriteria>(new UserSettingsCriteria()
                {
                    UserId = userId
                }));
            var userSettingResponse = await userSettingQuery.ExecuteQueryAsync();
            if (userSettingResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = userSettingResponse.ErrorMessage
                });
            }

            var userSettingCategories = userSettingResponse.Data;
            var coreSettingsQuery = new GetCoreSettingCategoriesQuery(
                DbContext,
                new Request<CoreSettingsCriteria>(new CoreSettingsCriteria()
                {
                    EntityType = EntityType.User,
                    SettingIds = userSettingCategories.Select(entity => entity.CoreSettingId).ToList()
                }));
            var coreSettingsResponse = await coreSettingsQuery.ExecuteQueryAsync();
            if (coreSettingsResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = coreSettingsResponse.ErrorMessage
                });
            }

            var settingCategories = Mapper.Map<List<SettingCategoryDto>>(coreSettingsResponse.Data);
            foreach (var settingCategory in settingCategories)
            {
                foreach (var setting in settingCategory.Settings)
                {
                    setting.Value = userSettingCategories
                        .FirstOrDefault(entity => entity.CoreSettingId.Equals(setting.Id))?.Value;
                }
            }

            return Response<List<SettingCategoryDto>>.Success(settingCategories, settingCategories.Count);
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateUserSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            var userId = UserContext.UserId;
            var query = new GetUserSettingsQuery(
                DbContext,
                new Request<UserSettingsCriteria>(new UserSettingsCriteria()
                {
                    UserId = userId,
                    CoreSettingId = settingId
                }));
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResponse.ErrorMessage
                });
            }
            if (queryResponse.Data.IsNullOrEmpty())
            {
                return Response<List<SettingCategoryDto>>.UnprocessableEntityError(new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString("No settings with core setting id {0} exist in user {1}", settingId, userId)
                });
            }

            var updateEntity = queryResponse.Data.FirstOrDefault();
            updateEntity.Value = payload.Value;

            var command = new UpdateEntitiesCommand<UsertSetting>(
                DbContext, updateEntity);
            var commandResponse = await command.ExecuteAsync();
            if (commandResponse.Failed)
            {
                return Response<List<SettingCategoryDto>>.BadRequestError(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = commandResponse.ErrorMessage
                });
            }

            return await GetUserSettingsAsync();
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
            entity.IsActive = true;

            var command = new UpdateEntitiesCommand<User>(
                DbContext, entity);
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
            entity.IsActive = false;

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

        private async Task CreateUserSettingsAsync(Guid userId)
        {
            var query = new GetCoreSettingCategoriesQuery(
                DbContext,
                new Request<CoreSettingsCriteria>(new CoreSettingsCriteria()
                {
                    EntityType = EntityType.User
                }));
            var queryResponse = await query.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return;

            var createEntities = new List<UsertSetting>();
            foreach (var setting in queryResponse.Data.SelectMany(a => a.CoreSettings))
            {
                createEntities.Add(new UsertSetting()
                {
                    UserId = userId,
                    CoreSettingId = setting.Id,
                    Value = SettingValueUtility.Instance().GetDefaultValue(setting.Type)
                });
            }

            var command = new CreateEntitiesCommand<UsertSetting>(
                DbContext, createEntities.ToArray());
            await command.ExecuteAsync();
        }
    }
}
