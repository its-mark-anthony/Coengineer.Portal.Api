using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class UserService : EntityServiceBase<
        AdministrationDbContext,
        User,
        UserDto,
        UserDetailsDto,
        UserCreateDto,
        UserUpdateDto>, IUserService
    {
        private readonly IUserContext _userContext;
        private readonly IRoleService _roleService;

        public UserService(AdministrationDbContext context, IMapper mapper, IRoleService roleService)
            : base(context, mapper)
        {
            _userContext = UserContext.GetInstance();
            _roleService = roleService;
        }

        public async override Task<ServiceCollectionResponse<UserDto>> GetEntitiesAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetEntitiesQuery<User>(DbContext, request,
                    user => user.Company, user => user.Position);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<UserDto>(error);
            }
        }

        public async override Task<ServiceEntityResponse<UserDetailsDto>> GetEntityAsync(Guid id)
        {
            try
            {
                var queryCriteria = new UserCriteria() { Id = id };
                var queryRequest = new GetUserByCriteriaQuery(DbContext, queryCriteria);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                return ResponseEntity(Mapper.Map<UserDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                // Get the user identity and return immediately once it was found
                async Task<ServiceEntityResponse<UserIdentityDto>> queryUserFunc()
                {
                    var queryCriteria = new UserCriteria() { Email = _userContext.Email };
                    var queryRequest = new GetUserByCriteriaQuery(DbContext, queryCriteria);
                    var queryResult = await queryRequest.ExecuteQueryAsync();
                    return ResponseEntity(Mapper.Map<UserIdentityDto>(queryResult.Result));
                }
                var queryResult = await queryUserFunc();
                if (queryResult.IsSuccessful && !Equals(queryResult.Data, null))
                {
                    return queryResult;
                }

                // Create User for the first time
                var userEntity = Mapper.Map<User>(_userContext);
                var createRequest = new CreateEntityCommand<User>(DbContext, userEntity);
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
                _userContext.UpdateUserId(createResult.Result.Id);
                if (!Equals(createResult.Result.CompanyId, null))
                {
                    _userContext.UpdateCompanyId((Guid)createResult.Result.CompanyId);
                }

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
                    UserId = createResult.Result.Id,
                    RoleId = queryRole.Data.Id
                };
                var createUserRoleRequest = new CreateEntityCommand<UserRole>(DbContext, userRole);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserIdentityDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<UserRoleDto>> GetUserRolesAsync(Guid userId, DbRequest request)
        {
            try
            {
                var queryRequest = new GetUserRolesQuery(DbContext, userId, request);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<UserRoleDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                var userRolePayload = new UserRole()
                {
                    UserId = userId,
                    RoleId = roleId
                };
                var userRoleRequest = new CreateEntityCommand<UserRole>(DbContext, userRolePayload);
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
                var queryCriteria = new UserRoleCriteria() { UserId = userId, RoleId = roleId };
                var queryRequest = new GetUserRoleByCriteriaQuery(DbContext, queryCriteria);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserRoleDto>(error);
                }

                var userMappedEntity = Mapper.Map<UserRole, UserRoleDto>(queryResult.Result);
                return ResponseEntity(userMappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserRoleDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                var userRoleCriteria = new UserRoleCriteria() { UserId = userId, RoleId = roleId };
                var userRoleRequest = new GetUserRoleByCriteriaQuery(DbContext, userRoleCriteria);
                var userRoleResult = await userRoleRequest.ExecuteQueryAsync();
                if (userRoleResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserRoleDto>(error);
                }

                // Execute entity deletion
                var deleteRequest = new DeleteEntityCommand<UserRole>(DbContext, userRoleResult.Result);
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

                var mappedEntity = Mapper.Map<UserRole, UserRoleDto>(userRoleResult.Result);
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserRoleDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<UserProjectDto>> GetUserProjectsAsync(Guid userId, DbRequest request)
        {
            try
            {
                var queryRequest = new GetUserProjectsQuery(DbContext, userId, request);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<UserProjectDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                // Create the user project item
                var userProject = new UserProject()
                {
                    UserId = userId,
                    ProjectId = projectId
                };
                var userProjectRequest = new CreateEntityCommand<UserProject>(DbContext, userProject);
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
                var queryCriteria = new UserProjectCriteria() { UserId = userId, ProjectId = projectId };
                var queryRequest = new GetUserProjectByCriteriaQuery(DbContext, queryCriteria);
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

                var userMappedEntity = Mapper.Map<UserProject, UserProjectDto>(queryResult.Result);
                return ResponseEntity(userMappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserProjectDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                var userProjectCriteria = new UserProjectCriteria() { UserId = userId, ProjectId = projectId };
                var userProjectRequest = new GetUserProjectByCriteriaQuery(DbContext, userProjectCriteria);
                var userProjectResult = await userProjectRequest.ExecuteQueryAsync();
                if (userProjectResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserProjectDto>(error);
                }

                // Execute entity deletion
                var deleteRequest = new DeleteEntityCommand<UserProject>(DbContext, userProjectResult.Result);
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

                var userMappedEntity = Mapper.Map<UserProject, UserProjectDto>(userProjectResult.Result);
                return ResponseEntity(userMappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserProjectDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<UserModuleApprovalPathDto>> GetUserModuleApprovalPathsAsync(
            Guid userId,
            DbRequest request)
        {
            try
            {
                var queryCriteria = new UserModuleApprovalPathsCriteria()
                {
                    UserId = userId
                };
                var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, queryCriteria, request);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<UserModuleApprovalPathDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            try
            {
                // Create the user module approval item
                var commandEntity = new UserModuleApprovalPath()
                {
                    UserId = userId,
                    ModuleId = moduleId,
                    ApprovalPathId = approvalPathId
                };
                var commandRequest = new CreateEntityCommand<UserModuleApprovalPath>(DbContext, commandEntity);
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
                var queryCriteria = new UserModuleApprovalPathsCriteria() { UserId = userId };
                var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, queryCriteria);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserModuleApprovalPathDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            try
            {
                var queryCriteria = new UserModuleApprovalPathsCriteria()
                {
                    UserId = userId,
                    ModuleId = moduleId,
                    ApprovalPathIds = new List<Guid>() { approvalPathId }
                };
                var queryRequest = new GetUserModuleApprovalPathsQuery(DbContext, queryCriteria);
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
                var deleteRequest = new DeleteEntityCommand<UserModuleApprovalPath>(DbContext, 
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<UserModuleApprovalPathDto>(error);
            }
        }
    }
}
