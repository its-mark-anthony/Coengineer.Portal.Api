using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Accounting.DataLayer;

namespace Coengineer.Portal.Accounting.Api
{
    public class ProcurementProfile : Profile
    {
        public ProcurementProfile()
        {
            CreateMap<Procurement, ProcurementDto>(MemberList.Destination).ReverseMap();
            CreateMap<Procurement, ProcurementCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Procurement, ProcurementUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementItem, ProcurementItemDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProcurementItem, ProcurementItemCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProcurementItem, ProcurementItemUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
