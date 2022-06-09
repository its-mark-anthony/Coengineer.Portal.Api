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

            CreateMap<ProcurementLineItem, ProcurementLineItemDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProcurementLineItem, ProcurementLineItemSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementCreateDto, ProcurementCreateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementUpdateDto, ProcurementUpdateCommandModel>(MemberList.Destination);

            CreateMap<ProcurementsCriteriaDto, ProcurementListingCriteria>(MemberList.Destination);

            CreateMap<ProcurementLineItemSaveDto, ProcurementLineItemCreateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementLineItemSaveDto, ProcurementLineItemUpdateCommandModel>(MemberList.Destination);
        }
    }
}
