using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Api
{
    public class CriteriaMappingProfile : Profile
    {
        public CriteriaMappingProfile()
        {
            CreateMap<ApprovalQueueCriteriaDto, ApprovalQueueCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetsCriteriaDto, TimesheetsCriteria>(MemberList.Destination).ReverseMap();
        }
    }
}
