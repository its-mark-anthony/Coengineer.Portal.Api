using System.Linq;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class TimeoffMappingProfile : Profile
    {
        public TimeoffMappingProfile()
        {
            CreateMap<TimeoffRangesCriteriaDto, TimeoffRangeListCriteria>(MemberList.Destination);
            CreateMap<TimeoffsCriteriaDto, TimeoffListCriteria>(MemberList.Destination);
            CreateMap<TimeoffRangeCreateDto, TimeoffCreateCommandModel>(MemberList.Destination);
            CreateMap<TimeoffRangeUpdateDto, TimeoffUpdateCommandModel>(MemberList.Destination);
        }
    }
}
