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

            CreateMap<ProcurementItem, ProcurementItemDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProcurementItem, ProcurementItemSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementCreateDto, ProcurementCreateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementUpdateDto, ProcurementUpdateCommandModel>(MemberList.Destination);

            CreateMap<ProcurementsCriteriaDto, ProcurementListingCriteria>(MemberList.Destination);

            CreateMap<ProcurementItemSaveDto, ProcurementItemCreateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementItemSaveDto, ProcurementItemUpdateCommandModel>(MemberList.Destination);
        }
    }
}
