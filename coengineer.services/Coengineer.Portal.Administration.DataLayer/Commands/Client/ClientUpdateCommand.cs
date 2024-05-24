using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IClientUpdateCommand : 
        IDbCommand2<ClientUpdateCommandModel, Client> { }

    public class ClientUpdateCommand : 
        DbCommandBase2<ClientUpdateCommandModel, Client>,
        IClientUpdateCommand
    {
        private Client _client;

        public ClientUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _client.Name = _cmd.Name;
            _client.Description = _cmd.Description;
            _client.AddressStreet = _cmd.Address?.Street;
            _client.AddressCity = _cmd.Address?.City;
            _client.AddressState = _cmd.Address?.State;
            _client.AddressCountry = _cmd.Address?.Country;
            _client.AddressPostalCode = _cmd.Address?.PostalCode;

            await Task.Run(() => { DbContext.UpdateRange(_client); });

            _result = _client;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _client = context.Clients
                .ConditionalWhere(() => _cmd.CompanyId.HasValue,
                    c => c.CompanyId == _cmd.CompanyId.Value)
                .Where(c => c.TenantId == UserContext.TenantId &&
                    c.Id == _cmd.ClientId)
                .FirstOrDefault();

            return !Equals(_client, null) && _client.Id != Guid.Empty;
        }
    }

    public class ClientUpdateCommandModel
    {
        public Guid? CompanyId { get; set; }
        public Guid ClientId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public AddressSaveDto Address { get; set; }
    }
}
