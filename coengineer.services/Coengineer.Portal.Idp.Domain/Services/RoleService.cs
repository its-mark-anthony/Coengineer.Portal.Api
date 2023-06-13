using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Domain
{
    public class RoleService : EntityServiceBase, IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public RoleService(
            ILogger<RoleService> logger,
            IMapper mapper,
            AuthDbContext context,
            RoleManager<ApplicationRole> roleManager)
            : base(context, mapper, logger)
        {
            _roleManager = roleManager;
        }

        public async Task<Response<List<RoleDto>>> GetRolesAsync(RoleQueryDto query)
        {
            try
            {
                var identityRoles = await _roleManager.Roles
                    .ConditionalWhere(() => !string.IsNullOrWhiteSpace(query.Name),
                        role => role.Name == query.Name)
                    .ApplyPaging(query.Paging)
                    .ToListAsync();

                var roleDtos = Mapper.Map<List<ApplicationRole>, List<RoleDto>>(identityRoles);
                return Response<List<RoleDto>>.Success(roleDtos);
            }
            catch (Exception ex)
            {
                return Response<List<RoleDto>>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<RoleDto>> CreateRoleAsync(RoleCreateDto request)
        {
            try
            {
                var identityRole = new ApplicationRole(request.Name);
                var identityResult = await _roleManager.CreateAsync(identityRole);
                if (!identityResult.Succeeded)
                {
                    throw new RequestException(identityResult.Errors);
                }

                var roleDto = Mapper.Map<ApplicationRole, RoleDto>(identityRole);
                return Response<RoleDto>.Success(roleDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<RoleDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<RoleDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<IdentityResult>> DeleteRoleAsync(string id)
        {
            try
            {
                // Find role associated with the name
                var identityRole = await _roleManager.FindByIdAsync(id);
                if (identityRole == null)
                {
                    throw new RequestException($"Cannot find role with id {id}");
                }

                // Delete the role
                var identityResult = await _roleManager.DeleteAsync(identityRole);
                if (!identityResult.Succeeded)
                {
                    throw new RequestException(identityResult.Errors);
                }
                return Response<IdentityResult>.Success(identityResult);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<IdentityResult>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<IdentityResult>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }
    }
}
