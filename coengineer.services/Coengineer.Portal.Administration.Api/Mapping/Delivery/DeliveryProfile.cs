using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class DeliveryProfile : Profile
    {
        public DeliveryProfile()
        {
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

            CreateMap<Delivery, DeliverySaveDto>(MemberList.Destination)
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
