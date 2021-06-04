using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Api
{
    public class CriteriaMappingProfile : Profile
    {
        public CriteriaMappingProfile()
        {
            CreateMap<ApprovalHistoriesCriteriaDto, ApprovalHistoriesCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPathsCriteriaDto, ApprovalPathsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalQueueCriteriaDto, ApprovalQueueCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetsCriteriaDto, TimesheetsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffsCriteriaDto, TimeoffsCriteria>(MemberList.Destination).ReverseMap();
        }
    }
}
