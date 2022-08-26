using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ModuleApprovalPathProfile : Profile
    {
        public ModuleApprovalPathProfile()
        {
            CreateMap<EntityModuleApprovalPathsCriteriaDto, EntityModuleApprovalPathListCriteria> (MemberList.Destination);
            CreateMap<EntityModuleApprovalPathSaveDto, EntityModuleApprovalPathSaveCommandModel> (MemberList.Destination);
        }
    }
}
