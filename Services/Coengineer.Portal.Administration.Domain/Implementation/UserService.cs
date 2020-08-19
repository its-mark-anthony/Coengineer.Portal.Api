using System;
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

        /// <summary>
        /// Gets user details based on id provided
        /// </summary>
        /// <param name="id">id to be obtained from database</param>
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

        /// <summary>
        /// Gets the user identity information
        /// </summary>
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
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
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
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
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

        /// <summary>
        /// Assigns the user to role based on specified id
        /// </summary>
        /// <param name="userId">User id of the user where the role will be assigned to</param>
        /// <param name="roleId">Role id of the role to be assigned</param>
        public async Task<ServiceEntityResponse<UserDetailsDto>> AssignUserRole(Guid userId, Guid roleId)
        {
            try
            {
                var userCriteria = new UserCriteria() { Id = userId };
                var userRequest = new GetUserByCriteriaQuery(DbContext, userCriteria);
                var userResult = await userRequest.ExecuteQueryAsync();
                if (userResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                // Throw an error when the role to be attached is already attached to the user.
                var userRoleFound = userResult.Result.UserRoles
                    .Where(userRole => userRole.RoleId.Equals(roleId));
                if (!userRoleFound.IsNullOrEmpty())
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.UserRoleExist, userRoleFound.First().Role)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                // Create the user role item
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
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                var userMappedEntity = Mapper.Map<User, UserDetailsDto>(userRoleResult.Result.User);
                return ResponseEntity(userMappedEntity);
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

        /// <summary>
        /// Deletes user role relationship record
        /// </summary>
        /// <param name="userId">User id of the user to delete the role</param>
        /// <param name="roleId">Role id to be deleted on the user role</param>
        public async Task<ServiceEntityResponse<UserDetailsDto>> DeleteUserRole(Guid userId, Guid roleId)
        {
            try
            {
                var userRoleCriteria = new UserRoleCriteria() { UserId = userId, RoleId = roleId};
                var userRoleRequest = new GetUserRoleByCriteriaQuery(DbContext, userRoleCriteria);
                var userRoleResult = await userRoleRequest.ExecuteQueryAsync();
                if (userRoleResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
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
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                var userMappedEntity = Mapper.Map<User, UserDetailsDto>(deleteResult.Result.User);
                return ResponseEntity(userMappedEntity);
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

        /// <summary>
        /// Assign user to the project based on provided id
        /// </summary>
        /// <param name="userId">User id of the user where the project should be assigned</param>
        /// <param name="projectId">Project id of the project to be attached</param>
        public async Task<ServiceEntityResponse<UserDetailsDto>> AssignUserProject(Guid userId, Guid projectId)
        {
            try
            {
                var userCriteria = new UserCriteria() { Id = userId };
                var userRequest = new GetUserByCriteriaQuery(DbContext, userCriteria);
                var userResult = await userRequest.ExecuteQueryAsync();
                if (userResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                // Throw an error when the project to be attached is already attached to the user.
                var userProjectFound = userResult.Result.UserProjects
                    .Where(userProject => userProject.ProjectId.Equals(projectId));
                if (!userProjectFound.IsNullOrEmpty())
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.UserProjectExist, userProjectFound.First().ProjectId)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
                }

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
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                var userMappedEntity = Mapper.Map<User, UserDetailsDto>(userProjectResult.Result.User);
                return ResponseEntity(userMappedEntity);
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

        /// <summary>
        /// Deletes user project relationship record
        /// </summary>
        /// <param name="userId">User id of the user to be deleted on the project</param>
        /// <param name="projectId">Project if to be removed from the user</param>
        public async Task<ServiceEntityResponse<UserDetailsDto>> DeleteUserProject(Guid userId, Guid projectId)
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
                    return ResponseEntityError<UserDetailsDto>(error);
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
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                var userMappedEntity = Mapper.Map<User, UserDetailsDto>(deleteResult.Result.User);
                return ResponseEntity(userMappedEntity);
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
    }
}
