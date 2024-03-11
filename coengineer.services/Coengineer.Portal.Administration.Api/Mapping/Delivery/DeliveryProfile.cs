using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.Api
{
    public class DeliveryProfile : Profile
    {
        public DeliveryProfile()
        {
            CreateMap<DeliverySaveDto, Delivery>(MemberList.Destination)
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

            CreateMap<DeliveryPatchDto, Delivery>(MemberList.Destination)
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

            CreateMap<DeliveryCriteriaDto, DeliveryQueryCriteria>(MemberList.Destination);
            CreateMap<DeliveryCreateDto, DeliveryCreateCommandModel>(MemberList.Destination);
        }
    }
}
