using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.EngineeringDb.DataLayer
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

        public DeviceReferenceDocumentCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = DbContext as EngineeringDbContext;

            _createEntityRef = new DeviceReferenceDocument()
            {
                DeviceId = _cmd.DeviceId,
                ReferenceDocumentTypeId = _cmd.ReferenceDocumentTypeId,
                ReferenceDocumentId = _cmd.ReferenceDocumentId,
                ReferenceDocument = AssetMapping.MapToReferenceDocument(_cmd.ReferenceDocument),
                ReferenceDocumentType = AssetMapping.MapToReferenceDocumentType(_cmd.ReferenceDocumentType),
            };

            // Update existing Reference Document
            if (!Equals(_cmd.ReferenceDocument?.Id, null) && _cmd.ReferenceDocument.Id != Guid.Empty)
            {
                var referenceDocument = context.ReferenceDocuments
                    .SingleOrDefault(document => document.Id == _cmd.ReferenceDocument.Id);
                if (referenceDocument != null)
                {
                    referenceDocument = AssetMapping.MapToReferenceDocument(_cmd.ReferenceDocument);
                    await Task.Run(() => DbContext.UpdateRange(referenceDocument));
                }
                _createEntityRef.ReferenceDocumentId = _cmd.ReferenceDocument.Id;
                _createEntityRef.ReferenceDocument = null;
            }

            // Update existing Reference Document Type
            if (!Equals(_cmd.ReferenceDocumentType?.Id, null) && _cmd.ReferenceDocumentType.Id != Guid.Empty)
            {
                var referenceDocumentType = context.ReferenceDocumentTypes
                    .SingleOrDefault(documentType => documentType.Id == _cmd.ReferenceDocumentType.Id);
                if (referenceDocumentType != null)
                {
                    referenceDocumentType = AssetMapping.MapToReferenceDocumentType(_cmd.ReferenceDocumentType);
                    await Task.Run(() => DbContext.UpdateRange(referenceDocumentType));
                }
                _createEntityRef.ReferenceDocumentTypeId = _cmd.ReferenceDocumentType.Id;
                _createEntityRef.ReferenceDocumentType = null;
            }

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = DbContext as EngineeringDbContext;

            _deviceReferenceDocuments = context.DeviceReferenceDocuments
                .Where(p => p.ReferenceDocumentId == _cmd.ReferenceDocumentId
                           && p.DeviceId == _cmd.DeviceId
                           && p.ReferenceDocumentTypeId == _cmd.ReferenceDocumentTypeId)
                .ToList();

            return !_cmd.DeviceId.Equals(Guid.Empty);
        }
    }

    public class DeviceReferenceDocumentCreateCommandModel
    {
        public Guid ReferenceDocumentId { get; set; }

        public Guid ReferenceDocumentTypeId { get; set; }

        public Guid DeviceId { get; set; }

        public ReferenceDocumentDto ReferenceDocument { get; set; }

        public ReferenceDocumentTypeDto ReferenceDocumentType { get; set; }
    }
}
