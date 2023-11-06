using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ClientMapping
    {
        public static ClientDto MapToClientDto(Client company)
        {
            return company == null ? null : new ClientDto
            {
                Id = company.Id,
                Name = company.Name,
            };
        }
    }
}
