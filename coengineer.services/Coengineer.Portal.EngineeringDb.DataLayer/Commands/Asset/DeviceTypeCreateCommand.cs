using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceTypeCreateCommand :
        IDbCommand2<DeviceTypeCreateCommandModel, DeviceType>
    { }

    public class DeviceTypeCreateCommand :
        DbCommandBase2<DeviceTypeCreateCommandModel, DeviceType>,
        IDeviceTypeCreateCommand
    {
        private DeviceType _createEntityRef;

        public DeviceTypeCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new DeviceType()
            {
                Type = _cmd.Type,
                Description = _cmd.Description,
                DeviceTypeIos = CreateDeviceTypeIoItems()
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var deviceType = context.DeviceTypes
                .Where(p => p.Type == _cmd.Type)
                .ToList();

            return !(!deviceType.IsNullOrEmpty() || deviceType.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Type));
        }

        private ICollection<DeviceTypeIo> CreateDeviceTypeIoItems()
        {
            if (_cmd.DeviceTypeIos.IsNullOrEmpty())
                return null;

            return _cmd.DeviceTypeIos
                .Select(item => new DeviceTypeIo()
                {
                    DeviceTypeId = item.DeviceTypeId,
                    IoType = item.IoType,
                    IoClassification = item.IoClassification,
                    IoDescription = item.IoDescription
                }).ToArray();
        }
    }

    public class DeviceTypeCreateCommandModel
    {
        public string Type { get; set; }
        public string Description { get; set; }
        public IEnumerable<DeviceTypeIoCreateCommandModel> DeviceTypeIos { get; set; }
    }
}
