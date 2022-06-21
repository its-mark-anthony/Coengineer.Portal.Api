using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class VendorProfile : Profile
    {
        public VendorProfile()
        {
            CreateMap<VendorSaveDto, Vendor>(MemberList.Destination)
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
                    opt => opt.MapFrom(source => source.Address.PostalCode));
        }
    }
}
