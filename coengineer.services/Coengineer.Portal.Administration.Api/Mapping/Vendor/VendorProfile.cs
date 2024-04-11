using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class VendorProfile : Profile
    {
        public VendorProfile()
        {
            CreateMap<VendorCreateDto, VendorCreateCommandModel>(MemberList.Destination);
            CreateMap<VendorUpdateDto, VendorUpdateCommandModel>(MemberList.Destination);
            CreateMap<VendorPatchDto, Vendor>(MemberList.Destination)
                .ForPath(
                    destination => destination.AddressStreet,
                    opt => opt.MapFrom(source => source.Address.Street))
                .ForPath(
                    destination => destination.AddressCity,
                    opt => opt.MapFrom(source => source.Address.City))
                .ForPath(
                    destination => destination.AddressState,
                    opt => opt.MapFrom(source => source.Address.State))
                .ForPath(
                    destination => destination.AddressCountry,
                    opt => opt.MapFrom(source => source.Address.Country))
                .ForPath(
                    destination => destination.AddressPostalCode,
                    opt => opt.MapFrom(source => source.Address.PostalCode)).ForPatchableMembers();

            CreateMap<VendorContactCreateDto, VendorContactCreateCommandModel>(MemberList.Destination);
            CreateMap<VendorContactUpdateDto, VendorContactUpdateCommandModel>(MemberList.Destination);
            CreateMap<VendorContactPatchDto, VendorContactUpdateCommandModel>(MemberList.Destination).ForPatchableMembers();

            CreateMap<AttachmentRequestDto, VendorAttachmentSaveCommandModel>(MemberList.Destination)
                .ForMember(
                    destination => destination.VendorAttachmentId,
                    opt => opt.MapFrom(source => source.Id));

            CreateMap<VendorCriteriaDto, VendorQueryCriteria>(MemberList.Destination);

            CreateMap<VendorCreateDto, VendorCreateCommandModel>(MemberList.Destination);
        }
    }
}
