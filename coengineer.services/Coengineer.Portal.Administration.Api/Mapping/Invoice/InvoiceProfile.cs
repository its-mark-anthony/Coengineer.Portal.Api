using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using NodaTime;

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

            CreateMap<InvoicePatchDto, Invoice>(MemberList.Destination).ForPath(
                destination => destination.PaymentDate,
                opt => opt.MapFrom(source => source.InvoiceDate.Value.Plus(Duration.FromDays(30)))
                ).ForPatchableMembers();
            CreateMap<InvoiceLineItemPatchDto, InvoiceLineItem>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
