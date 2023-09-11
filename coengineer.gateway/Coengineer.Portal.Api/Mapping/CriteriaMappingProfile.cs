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
            CreateMap<ApprovalQueueCriteriaDto, ApprovalQueueCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ApproversCriteriaDto, ApproversCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectManagersCriteriaDto, ProjectManagersCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<PermissionsCriteriaDto, PermissionsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<RolePermissionsCriteriaDto, RolePermissionsCriteria>(MemberList.Destination).ReverseMap();
        }
    }
}
