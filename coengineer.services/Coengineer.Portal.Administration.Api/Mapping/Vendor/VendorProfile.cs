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

            CreateMap<VendorCriteriaDto, VendorQueryCriteria>(MemberList.Destination);

            CreateMap<VendorCreateDto, VendorCreateCommandModel>(MemberList.Destination);
        }
    }
}
