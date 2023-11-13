using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IClientCreateCommand :
        IDbCommand2<ClientCreateCommandModel, Client>
    { }

    public class ClientCreateCommand :
        DbCommandBase2<ClientCreateCommandModel, Client>,
        IClientCreateCommand
    {
        public ClientCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new Client()
            {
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
        public string Name { get; set; }
        public string Description { get; set; }
        public AddressSaveDto Address { get; set; }
    }
}
