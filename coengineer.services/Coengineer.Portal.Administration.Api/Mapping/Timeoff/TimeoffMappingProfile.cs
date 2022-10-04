using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using NodaTime;
using System;

namespace Coengineer.Portal.Administration.Api
{
    public class TimeoffMappingProfile : Profile
    {
        public TimeoffMappingProfile()
        {
            CreateMap<TimeoffRangesCriteriaDto, TimeoffRangeListCriteria>(MemberList.Destination);
            CreateMap<TimeoffsCriteriaDto, TimeoffListCriteria>(MemberList.Destination);
            CreateMap<TimeoffStatusCriteriaDto, TimeoffStatusMonthCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.Date,
                    opt => opt.MapFrom(source => source.Date ?? Instant.FromDateTimeOffset(DateTimeOffset.Now)));

            CreateMap<TimeoffRangeSaveDto, TimeoffSaveCommandModel>(MemberList.Destination);
        }
    }
}
