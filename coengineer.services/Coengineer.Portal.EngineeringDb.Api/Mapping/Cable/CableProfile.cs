using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public class CableProfile : Profile
    {
        public CableProfile()
        {
            CreateMap<CableCriteriaDto, CableCriteria>(MemberList.Destination);

            CreateMap<CableDto, Cable>(MemberList.Destination);
        }
    }
}
