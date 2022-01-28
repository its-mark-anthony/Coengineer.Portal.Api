using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Accounting.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Accounting.Api
{
    public class ProcurementProfile : Profile
    {
        public ProcurementProfile()
        {
            CreateMap<Procurement, ProcurementDto>(MemberList.Destination).ReverseMap();
            CreateMap<Procurement, ProcurementCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Procurement, ProcurementUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementDetail, ProcurementDetailDto>(MemberList.Destination).ReverseMap();
            CreateMap<Delivery, DeliveryDto>(MemberList.Destination)
                .ForPath(
                    destination => destination.Address.Street,
                    opt => opt.MapFrom(source => source.AddressStreet))
                .ForPath(
                    destination => destination.Address.City,
                    opt => opt.MapFrom(source => source.AddressCity))
                .ForPath(
                    destination => destination.Address.State,
                    opt => opt.MapFrom(source => source.AddressState))
                .ForPath(
                    destination => destination.Address.Country,
                    opt => opt.MapFrom(source => source.AddressCountry))
                .ForPath(
                    destination => destination.Address.PostalCode,
                    opt => opt.MapFrom(source => source.AddressPostalCode))
                .ReverseMap();

            CreateMap<Vendor, VendorDto>(MemberList.Destination)
                 .ForPath(
                    destination => destination.Address.Street,
                    opt => opt.MapFrom(source => source.AddressStreet))
                .ForPath(
                    destination => destination.Address.City,
                    opt => opt.MapFrom(source => source.AddressCity))
                .ForPath(
                    destination => destination.Address.State,
                    opt => opt.MapFrom(source => source.AddressState))
                .ForPath(
                    destination => destination.Address.Country,
                    opt => opt.MapFrom(source => source.AddressCountry))
                .ForPath(
                    destination => destination.Address.PostalCode,
                    opt => opt.MapFrom(source => source.AddressPostalCode))
                .ReverseMap();
        }
    }
}
