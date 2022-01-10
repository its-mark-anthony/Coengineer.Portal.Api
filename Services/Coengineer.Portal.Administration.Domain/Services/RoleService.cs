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

namespace Coengineer.Portal.Administration.Domain
{
    public class RoleService : EntityServiceBase<
        AdministrationDbContext>, IRoleService
    {
        public RoleService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper) { }

        public async Task<Response<RoleDto>> GetRoleAsync(Guid id)
        {
            var request = new Request<RolesCriteria>(new RolesCriteria() { Id = id });
            var query = new GetRolesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<RoleDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(response.Data.FirstOrDefault());
            return Response<RoleDto>.Success(mappedEntity);
        }

        public async Task<Response<List<RoleDto>>> GetRolesAsync(
            Request<RolesCriteria> request)
        {
            var queryRequest = new GetRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<RoleDto>>.BadRequestError(error);
            }

            return Response<List<RoleDto>>.Success(
                Mapper.Map<List<RoleDto>>(queryResult.Data), queryResult.TotalCount);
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
                RolesCriteria,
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
            var request = new Request<RolesCriteria>(new RolesCriteria()
            {
                Name = roleName
            });
            var queryRequest = new GetRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<RoleDto>.BadRequestError(error);
            }

            var role = queryResult.Data.FirstOrDefault();
            return Response<RoleDto>.Success(Mapper.Map<RoleDto>(role));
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
