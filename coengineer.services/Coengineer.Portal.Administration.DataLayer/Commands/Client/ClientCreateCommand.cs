using System;
using System.Linq;
using System.Threading.Tasks;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IClientCreateCommand :
        IDbCommand2<ClientCreateCommandModel, Client>
    { }

    public class ClientCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<ClientCreateCommandModel, Client>(dbContext, dbContext.UserContext),
        IClientCreateCommand
    {
        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new Client()
            {
                CompanyId = _cmd.CompanyId ?? UserContext.CompanyId,
                Name = _cmd.Name,
                Description = _cmd.Description,
                AddressStreet = _cmd.Address?.Street,
                AddressCity = _cmd.Address?.City,
                AddressState = _cmd.Address?.State,
                AddressCountry = _cmd.Address?.Country,
                AddressPostalCode = _cmd.Address?.PostalCode
            };

            await DbContext.AddAsync(createEntityRef);
            _result = createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var clientExists = context.Clients.AsNoTracking()
                .Where(c => c.TenantId == UserContext.TenantId)
                .Any(c => c.Name == _cmd.Name);
            if (clientExists)
            {
                _errorMessages.Add($"Client Name: {_cmd.Name}, already exist. Please set a different name.");
                return false;
            }

            return true;
        }
    }

    public class ClientCreateCommandModel
    {
        public Guid? CompanyId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public AddressSaveDto Address { get; set; }
    }
}
