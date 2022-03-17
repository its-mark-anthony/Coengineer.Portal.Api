using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ClientEngagementProfile : Profile
    {
        public ClientEngagementProfile()
        {
            CreateMap<ProjectClientEngagementPurchaseOrder, ProjectClientPurchaseOrderDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectClientEngagementPurchaseOrder, ProjectClientPurchaseOrderCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectClientEngagementPurchaseOrder, ProjectClientPurchaseOrderUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectClientEngagementContract, ProjectClientContractDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectClientEngagementContract, ProjectClientContractCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectClientEngagementContract, ProjectClientContractUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
