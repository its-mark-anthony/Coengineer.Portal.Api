using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ClientMapping
    {
        public static ClientDto MapToClientDto(Client client)
        {
            return client == null ? null : new ClientDto
            {
                Id = client.Id,
                Name = client.Name,
                Description = client.Description,
                Address = new Shared.Address
                {
                    Street = client.AddressStreet,
                    City = client.AddressCity,
                    State = client.AddressState,
                    PostalCode = client.AddressPostalCode,
                    Country = client.AddressCountry,
                }
            };
        }
    }
}
