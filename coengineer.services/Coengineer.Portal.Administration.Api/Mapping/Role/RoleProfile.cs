using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<RolesCriteriaDto, RoleListCriteria>(MemberList.Destination);
        }
    }
}
