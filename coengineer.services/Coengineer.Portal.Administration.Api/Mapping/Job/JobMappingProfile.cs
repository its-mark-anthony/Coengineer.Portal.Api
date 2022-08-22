using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class JobMappingProfile : Profile
    {
        public JobMappingProfile()
        {
            CreateMap<JobsCriteriaDto, JobsListCriteria>(MemberList.Destination);
        }
    }
}
