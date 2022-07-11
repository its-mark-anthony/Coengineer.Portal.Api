using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<EngineeringDbProjectsCriteriaDto, EngineeringDbProjectCriteria>(MemberList.Destination);
        }
    }
}
