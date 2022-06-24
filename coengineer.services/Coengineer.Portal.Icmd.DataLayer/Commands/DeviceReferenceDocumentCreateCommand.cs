using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public interface IDeviceReferenceDocumentCreateCommand :
        IDbCommand2<DeviceReferenceDocumentCreateCommandModel, DeviceReferenceDocument>
    { }

    public class DeviceReferenceDocumentCreateCommand :
        DbCommandBase2<DeviceReferenceDocumentCreateCommandModel, DeviceReferenceDocument>,
        IDeviceReferenceDocumentCreateCommand
    {
        private ICollection<DeviceReferenceDocument> _deviceReferenceDocuments;
        private DeviceReferenceDocument _createEntityRef;

        public DeviceReferenceDocumentCreateCommand(IcmdDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new DeviceReferenceDocument()
            {
                ReferenceDocumentId = _cmd.ReferenceDocumentId,
                DeviceId = _cmd.DeviceId
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as IcmdDbContext);

            _deviceReferenceDocuments = context.DeviceReferenceDocuments
                .Where(p => p.ReferenceDocumentId == _cmd.ReferenceDocumentId
                           && p.DeviceId == _cmd.DeviceId)
                .ToList();

            return !_cmd.DeviceId.Equals(Guid.Empty);
        }
    }

    public class DeviceReferenceDocumentCreateCommandModel
    {
        public Guid ReferenceDocumentId { get; set; }

        public Guid DeviceId { get; set; }
    }
}
