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
        /// <returns></returns>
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
    }
}
