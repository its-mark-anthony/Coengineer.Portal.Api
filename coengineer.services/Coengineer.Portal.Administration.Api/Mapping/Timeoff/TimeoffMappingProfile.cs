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
            CreateMap<Timeoff, TimeoffDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffReportResponseDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffRange, TimeoffRangeDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffRange, TimeoffRangeCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Timeoff, TimeoffRangeCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimeoffRangeUpdateDto, TimeoffUpdateCommandModel>(MemberList.Destination);
        }
    }
}
