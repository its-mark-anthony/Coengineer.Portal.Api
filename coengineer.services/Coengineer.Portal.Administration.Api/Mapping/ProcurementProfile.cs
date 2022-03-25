using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ProcurementProfile : Profile
    {
        public ProcurementProfile()
        {
            CreateMap<Procurement, ProcurementDto>(MemberList.Destination).ReverseMap();
            CreateMap<Procurement, ProcurementCreate>(MemberList.Destination).ReverseMap();
            CreateMap<Procurement, ProcurementUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementItem, ProcurementItemDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProcurementItem, ProcurementItemSaveDto>(MemberList.Destination).ReverseMap();
        }
    }
}
