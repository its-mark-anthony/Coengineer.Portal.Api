using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class InvoiceProfile : Profile
    {
        public InvoiceProfile()
        {
            CreateMap<InvoicesCriteriaDto, InvoiceListCriteria>(MemberList.Destination);

            CreateMap<InvoiceCreateDto, InvoiceCreateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceUpdateDto, InvoiceUpdateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceLineItemSaveDto, InvoiceLineItemCreateCommandModel>(MemberList.Destination);
            CreateMap<InvoiceLineItemSaveDto, InvoiceLineItemUpdateCommandModel>(MemberList.Destination);
        }
    }
}
