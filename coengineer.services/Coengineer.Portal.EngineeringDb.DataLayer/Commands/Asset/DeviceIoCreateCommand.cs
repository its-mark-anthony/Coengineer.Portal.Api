using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceIoCreateCommand :
        IDbCommand2<DeviceIoCreateCommandModel, DeviceIo>
    { }

    public class DeviceIoCreateCommand :
        DbCommandBase2<DeviceIoCreateCommandModel, DeviceIo>,
        IDeviceIoCreateCommand
    {
        private ICollection<DeviceIo> _deviceIos;
        private DeviceIo _createEntityRef;

        public DeviceIoCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = DbContext as EngineeringDbContext;

            _createEntityRef = new DeviceIo()
            {
                DeviceId = _cmd.DeviceId,
                IoType = _cmd.IoType,
                IoClassification = _cmd.IoClassification,
                IoDescription = _cmd.IoDescription,
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = DbContext as EngineeringDbContext;

            _deviceIos = context.DeviceIos
                .Where(p => p.DeviceId == _cmd.DeviceId)
                .ToList();

            return !_cmd.DeviceId.Equals(Guid.Empty);
        }
    }

    public class DeviceIoCreateCommandModel
    {
        public Guid DeviceId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }
    }
}
