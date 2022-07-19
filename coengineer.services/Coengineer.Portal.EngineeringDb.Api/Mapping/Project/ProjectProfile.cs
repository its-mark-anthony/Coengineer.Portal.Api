using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<EngineeringDbProjectsCriteriaDto, ProjectCriteria>(MemberList.Destination);
            CreateMap<EngineeringDbProjectCreateDto, ProjectCreateCommandModel>(MemberList.Destination);
            CreateMap<EngineeringDbProjectUpdateDto, ProjectUpdateCommandModel>(MemberList.Destination);
            CreateMap<EngineeringDbProjectPatchDto, Project>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
