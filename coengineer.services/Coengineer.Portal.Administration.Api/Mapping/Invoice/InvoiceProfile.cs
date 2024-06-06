using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class InvoiceProfile : Profile
    {
        public InvoiceProfile()
        {
            CreateMap<InvoicesCriteriaDto, InvoiceListCriteria>(MemberList.Destination);

            CreateMap<InvoiceCreateDto, InvoiceCreateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceUpdateDto, InvoiceUpdateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceLineItemSaveDto, InvoiceLineItemSaveModel>(MemberList.Destination);

            CreateMap<InvoiceLineItemSaveDto, InvoiceLineItemCreateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceLineItemSaveDto, InvoiceLineItemUpdateCommandModel>(MemberList.Destination);

            CreateMap<InvoicePatchDto, Invoice>(MemberList.Destination).ForPatchableMembers();
            CreateMap<InvoiceLineItemPatchDto, InvoiceLineItem>(MemberList.Destination).ForPatchableMembers();

            CreateMap<InvoiceVendorSaveDto, InvoiceVendor>(MemberList.Destination)
                .ForPath(
                   destination => destination.AddressStreet,
                   opt => opt.MapFrom(source => source.Address.Street))
    .           ForPath(
                   destination => destination.AddressCity,
                   opt => opt.MapFrom(source => source.Address.City))
    .           ForPath(
                   destination => destination.AddressState,
                   opt => opt.MapFrom(source => source.Address.State))
    .           ForPath(
                   destination => destination.AddressCountry,
                   opt => opt.MapFrom(source => source.Address.Country))
    .           ForPath(
                   destination => destination.AddressPostalCode,
                   opt => opt.MapFrom(source => source.Address.PostalCode));

            CreateMap<InvoiceSplitSaveDto, InvoiceSplitCreateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceSplitItemSaveDto, InvoiceSplitItemCreateCommandModel>(MemberList.Destination);
        }
    }
}
