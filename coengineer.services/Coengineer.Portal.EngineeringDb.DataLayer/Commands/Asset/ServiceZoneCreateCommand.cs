using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IServiceZoneCreateCommand :
        IDbCommand2<ServiceZoneCreateCommandModel, ServiceZone>
    { }

    public class ServiceZoneCreateCommand :
        DbCommandBase2<ServiceZoneCreateCommandModel, ServiceZone>,
        IServiceZoneCreateCommand
    {
        private ServiceZone _createEntityRef;

        public ServiceZoneCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ServiceZone()
            {
                Zone = _cmd.Zone
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var serviceZone = context.ServiceZones
                .Where(p => p.Zone == _cmd.Zone)
                .ToList();

            return !(!serviceZone.IsNullOrEmpty() || serviceZone.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Zone));
        }
    }

    public class ServiceZoneCreateCommandModel
    {
        public string Zone { get; set; }
    }
}
