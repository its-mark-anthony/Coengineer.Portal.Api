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

        public async Task<ServiceEntityResponse<RoleDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<RolesCriteria>(new RolesCriteria() { Id = id });
            var query = new GetRolesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<RoleDto>(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(response.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceCollectionResponse<RoleDto>> GetEntitiesAsync(
            DbRequest<RolesCriteria> request)
        {
            var queryRequest = new GetRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseCollectionError<RoleDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<RoleDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<RoleDto>> CreateEntityAsync(
            RoleCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<RoleDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Execute creation
            var entity = Mapper.Map<Role>(createPayload);
            var command = new CreateEntitiesCommand<Role>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<RoleDto>(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(response.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<RoleDto>> UpdateEntityAsync(
            Guid id,
            RoleUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<RoleDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Get the entity details first
            var request = new DbRequest<RolesCriteria>(new RolesCriteria() { Id = id });
            var query = new GetRolesQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<RoleDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<RoleDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, getResponse.Result.FirstOrDefault());
            var command = new UpdateEntitiesCommand<Role>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return ResponseEntityError<RoleDto>(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(updateResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<RoleDto>> DeleteEntityAsync(
            Guid id)
        {
            // Get the entity details first
            var request = new DbRequest<RolesCriteria>(new RolesCriteria() { Id = id });
            var query = new GetRolesQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<RoleDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<RoleDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<Role>(DbContext, getResponse.Result.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return ResponseEntityError<RoleDto>(error);
            }

            var mappedEntity = Mapper.Map<RoleDto>(deleteResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<RoleDto>> GetRoleByNameAsync(string roleName)
        {
            var request = new DbRequest<RolesCriteria>(new RolesCriteria()
            {
                Name = roleName
            });
            var queryRequest = new GetRolesQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<RoleDto>(error);
            }

            var role = queryResult.Result.FirstOrDefault();
            return ResponseEntity(Mapper.Map<RoleDto>(role));
        }

        public async Task<ServiceCollectionResponse<RolePermissionDto>> GetRolePermissionsAsync(
            Guid roleId,
            DbRequest<RolePermissionsCriteria> request)
        {
            request.Criteria.RoleId = roleId;
            request.Criteria.IncludeRole = true;
            request.Criteria.IncludePermissions = true;

            var queryRequest = new GetRolePermissionsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<RolePermissionDto>(error);
            }

            var mappedEntities = Mapper.Map<List<RolePermissionDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }
    }
}
