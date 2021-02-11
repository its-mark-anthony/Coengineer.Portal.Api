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
        AdministrationDbContext, 
        Role, 
        RoleDto, 
        RoleDto, 
        RoleCreateDto, 
        RoleUpdateDto,
        RolesCriteria>, IRoleService
    {
        public RoleService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }

        public override async Task<ServiceCollectionResponse<RoleDto>> GetEntitiesAsync(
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
