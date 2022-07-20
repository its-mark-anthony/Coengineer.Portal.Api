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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class RoleService : EntityServiceBase<
        AdministrationDbContext>, IRoleService
    {
        private readonly IRoleListQuery _listQuery;

        public RoleService(
            AdministrationDbContext context,
            ILogger<RoleService> logger,
            IMapper mapper,
            IRoleListQuery listQuery)
            : base(context, context.UserContext, mapper, logger) 
        {
            _listQuery = listQuery;
        }

        public async Task<Response<RoleDto>> GetRoleAsync(Guid id)
        {
            try
            {
                var role = await _listQuery
                    .GetQuery(new RoleListCriteria() { Id = id})
                    .FirstOrDefaultAsync();

                return Response<RoleDto>.Success(role);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<RoleDto>.BadRequestError(
                    $"Error while retrieving role with id: {id}.");
            }
        }

        public async Task<Response<List<RoleDto>>> GetRolesAsync(
            RolesCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<RoleListCriteria>(criteria);
                var roles = await _listQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _listQuery.GetTotalCount();

                return Response<List<RoleDto>>.Success(roles, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<RoleDto>>.BadRequestError(
                    $"Error while retrieving roles.");
            }
        }

        public async Task<Response<RoleDto>> CreateRoleAsync(
            RoleCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<RoleDto>.UnprocessableEntityError(error);
            }

            // Execute creation
            return await CreateEntityAsync<
                Role,
                RoleCreateDto,
                RoleDto>(createPayload);
        }

        public async Task<Response<RoleDto>> UpdateRoleAsync(
            Guid id,
            RoleUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<RoleDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            return await UpdateEntityAsync<
                Role,
                RoleUpdateDto,
                RolesCriteriaDto,
                RoleDto>(id, updatePayload);
        }

        public async Task<Response<RoleDto>> DeleteRoleAsync(
            Guid id)
        {
            // Execute deletion
            return await DeleteEntityAsync<
                Role,
                RoleDto>(id);
        }

        public async Task<Response<RoleDto>> GetRoleByNameAsync(string roleName)
        {
            try
            {
                var role = await _listQuery
                    .GetQuery(new RoleListCriteria() { Name = roleName })
                    .FirstOrDefaultAsync();

                return Response<RoleDto>.Success(role);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<RoleDto>.BadRequestError(
                    $"Error while retrieving role with name: {roleName}");
            }
        }

        public async Task<Response<List<RolePermissionDto>>> GetRolePermissionsAsync(
            Guid roleId,
            Request<RolePermissionsCriteria> request)
        {
            request.Criteria.RoleId = roleId;
            request.Criteria.IncludeRole = true;
            request.Criteria.IncludePermissions = true;

            var queryRequest = new GetRolePermissionsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<RolePermissionDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<RolePermissionDto>>(queryResult.Data);
            return Response<List<RolePermissionDto>>.Success(mappedEntities, queryResult.TotalCount);
        }
    }
}
