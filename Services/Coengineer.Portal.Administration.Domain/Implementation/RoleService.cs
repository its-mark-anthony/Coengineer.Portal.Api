using System;
using System.Collections.Generic;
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
        RoleUpdateDto>, IRoleService
    {
        public RoleService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        /// <summary>
        /// Gets role based on its name provided
        /// </summary>
        /// <param name="roleName">Role name to be obtained</param>
        public async Task<ServiceEntityResponse<RoleDto>> GetRoleByNameAsync(string roleName)
        {
            var queryCriteria = new RoleCriteria() { Name = roleName };
            var queryRequest = new GetRoleByCriteriaQuery(DbContext, queryCriteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<RoleDto>(error);
            }
            return ResponseEntity(Mapper.Map<RoleDto>(queryResult.Result));
        }

        /// <summary>
        /// Get Role Permissions based on role id provided
        /// </summary>
        /// <param name="roleId">Role id where to get the permissions</param>
        /// <param name="request">Request details for querying the data</param>
        public async Task<ServiceCollectionResponse<RolePermissionDto>> GetRolePermissionsAsync(Guid roleId, DbRequest request)
        {
            try
            {
                var queryRequest = new GetRolePermissionsQuery(DbContext, roleId, request);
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<RolePermissionDto>(error);
            }
        }
    }
}
