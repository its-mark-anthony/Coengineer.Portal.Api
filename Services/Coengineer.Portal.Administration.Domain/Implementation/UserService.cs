using System;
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
        /// Gets the user based on the email provided
        /// </summary>
        /// <param name="userEmail">User email to be obtained</param>
        public async Task<ServiceEntityResponse<UserDetailsDto>> GetUserByEmail(string userEmail)
        {
            try
            {
                var queryRequest = new GetUserByEmailQuery(DbContext, userEmail);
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
                    var userEmail = _userContext.Email;
                    var queryRequest = new GetUserByEmailQuery(DbContext, userEmail);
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
    }
}
