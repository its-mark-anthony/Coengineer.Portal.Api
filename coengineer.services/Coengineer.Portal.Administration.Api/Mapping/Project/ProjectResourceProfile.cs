using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ProjectResourceProfile : Profile
    {
        public ProjectResourceProfile()
        {
            CreateMap<ProjectResourceCriteriaDto, ProjectResourceCriteria>(MemberList.Destination);
            CreateMap<ProjectUserBillingCriteriaDto, ProjectUserBillingCriteria>(MemberList.Destination);
        }
    }
}
