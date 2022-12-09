using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public class IoListProfile : Profile
    {
        public IoListProfile()
        {
            CreateMap<IoListCriteriaDto, IoListCriteria>(MemberList.Destination);
        }
    }
}
