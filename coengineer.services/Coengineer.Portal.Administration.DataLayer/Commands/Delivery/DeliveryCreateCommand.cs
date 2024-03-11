using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IDeliveryCreateCommand :
        IDbCommand2<DeliveryCreateCommandModel, Delivery>
    { }

    public class DeliveryCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<DeliveryCreateCommandModel, Delivery>(dbContext, dbContext.UserContext),
        IDeliveryCreateCommand
    {
        protected override async Task BuildCommandAsync()
        {
            var createEntityRef = new Delivery()
            {
                ContactUserName = _cmd.Name,
                ContactPhone = _cmd.PhoneNumber,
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

            var deliveryExists = context.Deliveries.AsNoTracking()
                .Any(v => v.ContactUserName == _cmd.Name);
            if (deliveryExists)
            {
                _errorMessages.Add($"Delivery Contact Name: {_cmd.Name}," +
                    $" already exist. Please set a different delivery contact name.");
                return false;
            }

            return true;
        }
    }

    public class DeliveryCreateCommandModel
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public AddressSaveDto Address { get; set; }
    }
}
