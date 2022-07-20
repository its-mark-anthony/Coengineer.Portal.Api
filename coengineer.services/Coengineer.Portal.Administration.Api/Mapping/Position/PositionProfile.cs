using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class PositionProfile : Profile
    {
        public PositionProfile()
        {
            CreateMap<PositionsCriteriaDto, PositionListCriteria>(MemberList.Destination);
        }
    }
}
