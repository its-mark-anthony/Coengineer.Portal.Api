using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Infrastructure;
using Coengineer.Portal.Idp.Infrastructure.Properties;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Idp.Domain
{
    public class UserService : EntityServiceBase, IUserService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<ApplicationRole> roleManager;

        public UserService(
            ILogger<UserService> logger,
            IMapper mapper,
            AuthDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
            : base(context, mapper, logger)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public async Task<Response<AuthUserDto>> GetUserInformationAsync(AuthUserCriteriaDto criteria)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await userManager.FindByEmailAsync(criteria.EmailAddress);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        Resource.GetString(InfrastructureResource.UserNotFound, criteria.EmailAddress));
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<AuthUserDto>.Success(new AuthUserDto
                {
                    Id = Guid.Parse(userInfo.Id),
                    FirstName = userInfo.FirstName,
                    LastName = userInfo.LastName,
                    Email = userInfo.Email,
                    Roles = userRoles
                });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthUserDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthUserDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthRoleDto>> GetUserRolesAsync(Guid id)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await userManager.FindByIdAsync(id.ToString());
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        Resource.GetString(InfrastructureResource.UserNotFound, id));
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<AuthRoleDto>.Success(new AuthRoleDto { Roles = userRoles });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthRoleDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthRoleDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthRoleDto>> CreateUserRolesAsync(Guid id, AuthUserRoleCreateDto payload)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await userManager.FindByIdAsync(id.ToString());
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        Resource.GetString(InfrastructureResource.UserNotFound, id));
                }

                // Check if roles is provided
                if (Equals(payload.Roles, null) || !payload.Roles.Any())
                    throw new RequestException(ErrorCode.BadRequest,$"Roles is not provided.");

                foreach (var role in payload.Roles)
                {
                    // Validate each roles
                    var isExist = await roleManager.RoleExistsAsync(role);

                    if (!isExist)
                        throw new RequestException(ErrorCode.RoleNotFound, $"Unable to find role {role}.");
                }

                // Add roles to user
                var dbResult = await userManager.AddToRolesAsync(userInfo, payload.Roles);
                if (!dbResult.Succeeded)
                {
                    throw new RequestException(dbResult.Errors);
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<AuthRoleDto>.Success(new AuthRoleDto { Roles = userRoles });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthRoleDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthRoleDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthRoleDto>> SaveUserRolesAsync(Guid id, AuthUserRoleSaveDto payload)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await userManager.FindByIdAsync(id.ToString());
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        Resource.GetString(InfrastructureResource.UserNotFound, id));
                }

                // Get User roles
                var currentUserRoles = await userManager.GetRolesAsync(userInfo);

                // Check if roles is provided
                if (Equals(payload.Roles, null) || !payload.Roles.Any())
                    throw new RequestException(ErrorCode.BadRequest, $"Roles is not provided.");

                foreach (var role in payload.Roles)
                {
                    // Validate each roles
                    var isExist = await roleManager.RoleExistsAsync(role);

                    if (!isExist)
                        throw new RequestException(ErrorCode.RoleNotFound, $"Unable to find role {role}.");
                }

                // Remove all roles
                if (currentUserRoles.Any())
                    await userManager.RemoveFromRolesAsync(userInfo, currentUserRoles);

                // Add roles to user
                var dbResult = await userManager.AddToRolesAsync(userInfo, payload.Roles);
                if (!dbResult.Succeeded)
                {
                    throw new RequestException(dbResult.Errors);
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<AuthRoleDto>.Success(new AuthRoleDto { Roles = userRoles });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthRoleDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthRoleDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthRoleDto>> DeleteUserRolesAsync(Guid id, string role)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await userManager.FindByIdAsync(id.ToString());
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        Resource.GetString(InfrastructureResource.UserNotFound, id));
                }

                // Check if roles is provided
                if (string.IsNullOrEmpty(role))
                    throw new RequestException(ErrorCode.BadRequest, $"Roles is not provided.");

                // Validate each roles
                var isExist = await roleManager.RoleExistsAsync(role);
                if (!isExist)
                {
                    throw new RequestException(ErrorCode.RoleNotFound, $"Unable to find role {role}.");
                }

                // Remove roles of user.
                var dbResult = await userManager.RemoveFromRoleAsync(userInfo, role);
                if (!dbResult.Succeeded)
                {
                    throw new RequestException(dbResult.Errors);
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<AuthRoleDto>.Success(new AuthRoleDto { Roles = userRoles });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthRoleDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthRoleDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }
    }
}