using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class DeliveryMapping
    {
        public static DeliveryDto MapToDeliveryDto(Delivery delivery)
        {
            return delivery == null ? null : new DeliveryDto
            {
                Id = delivery.Id,
                ContactUserId = delivery.ContactUserId,
                ContactUserName = delivery.ContactUserName,
                ContactPhone = delivery.ContactPhone,
                Instructions = delivery.Instructions,
                Address = new Address
                {
                    Street = delivery.AddressStreet,
                    City = delivery.AddressCity,
                    State = delivery.AddressState,
                    Country = delivery.AddressCountry,
                    PostalCode = delivery.AddressPostalCode
                }
            };
        }

        public static Delivery MapDeliverySaveDtotoDelivery(DeliverySaveDto entity)
        {
            return entity == null ? null : new Delivery
            {
                Id = entity.Id ?? Guid.Empty,
                ContactUserId = entity.ContactUserId,
                ContactUserName = entity.ContactUserName,
                ContactPhone = entity.ContactPhone,
                Instructions = entity.Instructions,
                AddressStreet = entity.Address?.Street,
                AddressCity = entity.Address?.City,
                AddressState = entity.Address?.State,
                AddressCountry = entity.Address?.Country,
                AddressPostalCode = entity.Address?.PostalCode
            };
        }
    }
}
