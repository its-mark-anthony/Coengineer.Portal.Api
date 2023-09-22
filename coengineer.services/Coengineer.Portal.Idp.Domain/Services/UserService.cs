using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Infrastructure;
using Coengineer.Portal.Idp.Infrastructure.Properties;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Domain
{
    public class UserService : EntityServiceBase, IUserService
    {
        private readonly UserManager<AuthUser> userManager;
        private readonly RoleManager<AuthRole> roleManager;

        public UserService(
            ILogger<UserService> logger,
            IMapper mapper,
            AuthDbContext context,
            UserManager<AuthUser> userManager,
            RoleManager<AuthRole> roleManager)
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

        public async Task<Response<List<AuthRoleDto>>> GetUserRolesAsync(Guid id)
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
                var rolesDto = userRoles.Select(role => new AuthRoleDto() { Name = role }).ToList();
                return Response<List<AuthRoleDto>>.Success(rolesDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<List<AuthRoleDto>>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<List<AuthRoleDto>>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<IdResponseDto>> CreateUserRolesAsync(Guid id, AuthUserRoleCreateDto payload)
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
                    throw new RequestException(dbResult.Errors.Select(error => error.Description).ToArray());
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<IdResponseDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<IdResponseDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<IdResponseDto>> SaveUserRolesAsync(Guid id, AuthUserRoleSaveDto payload)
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
                    throw new RequestException(dbResult.Errors.Select(error => error.Description).ToArray());
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<IdResponseDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<IdResponseDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<IdResponseDto>> DeleteUserRolesAsync(Guid id, string role)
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
                    throw new RequestException(dbResult.Errors.Select(error => error.Description).ToArray());
                }

                // Obtain roles of user.
                var userRoles = await userManager.GetRolesAsync(userInfo);
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<IdResponseDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<IdResponseDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }
    }
}