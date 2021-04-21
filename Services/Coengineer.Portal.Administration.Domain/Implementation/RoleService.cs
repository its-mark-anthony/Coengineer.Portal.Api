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
        public RoleService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }

        public async Task<Response<RoleDto>> GetEntityAsync(Guid id)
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

        public async Task<Response<List<RoleDto>>> GetEntitiesAsync(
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

        public async Task<Response<RoleDto>> CreateEntityAsync(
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
            var entity = Mapper.Map<Role>(createPayload);
            var command = new CreateEntitiesCommand<Role>(DbContext, entity);
            var response = await command.ExecuteAsync();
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

        public async Task<Response<RoleDto>> UpdateEntityAsync(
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

            // Get the entity details first
            var request = new Request<RolesCriteria>(new RolesCriteria() { Id = id });
            var query = new GetRolesQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<RoleDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<RoleDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, getResponse.Data.FirstOrDefault());
            var command = new UpdateEntitiesCommand<Role>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return Response<RoleDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(updateResponse.Data.FirstOrDefault());
            return Response<RoleDto>.Success(mappedEntity);
        }

        public async Task<Response<RoleDto>> DeleteEntityAsync(
            Guid id)
        {
            // Get the entity details first
            var request = new Request<RolesCriteria>(new RolesCriteria() { Id = id });
            var query = new GetRolesQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<RoleDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<RoleDto>.UnprocessableEntityError(error);
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<Role>(DbContext, getResponse.Data.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<RoleDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(deleteResponse.Data.FirstOrDefault());
            return Response<RoleDto>.Success(mappedEntity);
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
