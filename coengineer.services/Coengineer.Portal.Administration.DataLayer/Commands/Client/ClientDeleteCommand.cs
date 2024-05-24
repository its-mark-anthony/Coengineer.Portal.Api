using Coengineer.Portal.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IClientDeleteCommand : 
        IDbCommand2<ClientDeleteCommandModel> { }

    public class ClientDeleteCommand : 
        DbCommandBase2<ClientDeleteCommandModel>,
        IClientDeleteCommand
    {
        private Client _client;

        public ClientDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_client));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _client = context.Clients
                .ConditionalWhere(() => _cmd.CompanyId.HasValue,
                c => c.CompanyId == _cmd.CompanyId.Value)
                .FirstOrDefault(p => p.Id == _cmd.ClientId);

            return !Equals(_client, null) &&
                !Equals(_cmd.ClientId, Guid.Empty);
        }
    }

    public class ClientDeleteCommandModel
    { 
        public Guid? CompanyId { get; set; }
        public Guid ClientId { get; set; }
    }
}
