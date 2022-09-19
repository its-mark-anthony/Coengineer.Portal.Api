using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceTypeIoCreateCommand :
        IDbCommand2<DeviceTypeIoCreateCommandModel, DeviceTypeIo>
    { }

    public class DeviceTypeIoCreateCommand :
        DbCommandBase2<DeviceTypeIoCreateCommandModel, DeviceTypeIo>,
        IDeviceTypeIoCreateCommand
    {
        private DeviceTypeIo _createEntityRef;

        public DeviceTypeIoCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new DeviceTypeIo()
            {
                DeviceTypeId = _cmd.DeviceTypeId,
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

            var deviceTypeIo = context.DeviceTypeIos
                .Where(p => p.DeviceTypeId == _cmd.DeviceTypeId
                    && p.IoClassification == _cmd.IoClassification
                    && p.IoType == _cmd.IoType)
                .ToList();

            return !(!deviceTypeIo.IsNullOrEmpty() || deviceTypeIo.Count != 0
                || _cmd.DeviceTypeId.Equals(Guid.Empty));
        }
    }

    public class DeviceTypeIoCreateCommandModel
    {
        public Guid DeviceTypeId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }
    }
}
