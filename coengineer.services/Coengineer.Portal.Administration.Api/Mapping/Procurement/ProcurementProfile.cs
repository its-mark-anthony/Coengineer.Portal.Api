using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ProcurementProfile : Profile
    {
        public ProcurementProfile()
        {
            CreateMap<ProcurementCreateDto, ProcurementCreateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementUpdateDto, ProcurementUpdateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementLineItemSaveDto, ProcurementLineItemSaveModel>(MemberList.Destination);

            CreateMap<ProcurementsCriteriaDto, ProcurementListCriteria>(MemberList.Destination);
            CreateMap<ProcurementsCriteriaDto, ProcurementSummaryQueryFilter>(MemberList.Destination);

            CreateMap<ProcurementLineItemSaveDto, ProcurementLineItemCreateCommandModel>(MemberList.Destination);
            CreateMap<ProcurementLineItemSaveDto, ProcurementLineItemUpdateCommandModel>(MemberList.Destination);

            CreateMap<ProcurementPatchDto, Procurement>(MemberList.Destination).ForPatchableMembers();
            CreateMap<ProcurementLineItemPatchDto, ProcurementLineItem>(MemberList.Destination).ForPatchableMembers();

            CreateMap<AttachmentRequestDto, ProcurementVendorInvoiceSaveCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.ProcurementVendorInvoiceId,
                    opt => opt.MapFrom(source => source.Id));

            CreateMap<AttachmentRequestDto, ProcurementDocketSaveCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.ProcurementDocketId,
                    opt => opt.MapFrom(source => source.Id));

            CreateMap<AttachmentRequestDto, ProcurementInvoiceSaveCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.ProcurementInvoiceId,
                    opt => opt.MapFrom(source => source.Id));
        }
    }
}
