using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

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
    }
}
