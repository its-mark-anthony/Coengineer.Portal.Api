using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceModelCreateCommand :
        IDbCommand2<DeviceModelCreateCommandModel, DeviceModel>
    { }

    public class DeviceModelCreateCommand :
        DbCommandBase2<DeviceModelCreateCommandModel, DeviceModel>,
        IDeviceModelCreateCommand
    {
        private DeviceModel _createEntityRef;

        public DeviceModelCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new DeviceModel()
            {
                Model = _cmd.Model,
                Description = _cmd.Description
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var deviceModel = context.DeviceModels
                .Where(p => p.Model == _cmd.Model)
                .ToList();

            return !(!deviceModel.IsNullOrEmpty() || deviceModel.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Model));
        }
    }

    public class DeviceModelCreateCommandModel
    {
        public string Model { get; set; }
        public string Description { get; set; }
    }
}
