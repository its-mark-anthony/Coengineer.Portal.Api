using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ClientEngagementProfile : Profile
    {
        public ClientEngagementProfile()
        {
            CreateMap<ProjectClientPurchaseOrderCriteriaDto, ProjectClientPurchaseOrderListCriteria>(MemberList.Destination);
            CreateMap<ProjectClientPurchaseOrderCreateDto, ProjectClientPurchaseOrderCreateCommandModel>(MemberList.Destination);
            CreateMap<ProjectClientPurchaseOrderUpdateDto, ProjectClientPurchaseOrderUpdateCommandModel>(MemberList.Destination);

            CreateMap<ProjectClientContractCriteriaDto, ProjectClientContractListCriteria>(MemberList.Destination);
            CreateMap<ProjectClientContractCreateDto, ProjectClientContractCreateCommandModel>(MemberList.Destination);
            CreateMap<ProjectClientContractUpdateDto, ProjectClientContractUpdateCommandModel>(MemberList.Destination);
        }
    }
}
