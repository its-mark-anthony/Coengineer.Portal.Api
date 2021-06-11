using System;
using System.Collections.Generic;
using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Api
{
    public class CriteriaMappingProfile : Profile
    {
        public CriteriaMappingProfile()
        {
            CreateMap<ApprovalHistoriesCriteriaDto, ApprovalHistoriesCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.EntityIds,
                    opt => opt.MapFrom(source => source.EntityId.HasValue ? new List<Guid>() { source.EntityId.Value } : null))
                .ReverseMap();
            CreateMap<ApprovalPathsCriteriaDto, ApprovalPathsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalQueueCriteriaDto, ApprovalQueueCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetsCriteriaDto, TimesheetsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffsCriteriaDto, TimeoffsCriteria>(MemberList.Destination).ReverseMap();
        }
    }
}
