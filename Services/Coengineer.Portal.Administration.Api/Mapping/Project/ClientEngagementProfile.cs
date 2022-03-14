using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ClientEngagementProfile : Profile
    {
        public ClientEngagementProfile()
        {
            CreateMap<ClientEngagementPurchaseOrder, ClientPurchaseOrderDto>(MemberList.Destination).ReverseMap();
            CreateMap<ClientEngagementPurchaseOrder, ClientPurchaseOrderCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ClientEngagementPurchaseOrder, ClientPurchaseOrderUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ClientEngagementContract, ClientContractDto>(MemberList.Destination).ReverseMap();
            CreateMap<ClientEngagementContract, ClientContractCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ClientEngagementContract, ClientContractUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
