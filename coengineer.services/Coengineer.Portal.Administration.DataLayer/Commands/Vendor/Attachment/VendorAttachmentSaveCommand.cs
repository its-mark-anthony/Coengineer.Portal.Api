using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorAttachmentSaveCommand :
        IDbCommand2<VendorAttachmentSaveCommandModel, IdResponseDto>
    { }

    public class VendorAttachmentSaveCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<VendorAttachmentSaveCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IVendorAttachmentSaveCommand
    {
        private VendorAttachment _saveEntityRef;

        protected override async Task BuildCommandAsync()
        {
            _saveEntityRef ??= new VendorAttachment();

            _saveEntityRef.FileName = _cmd.FileName;
            _saveEntityRef.FileUrl = _cmd.FileUrl;
            _saveEntityRef.VendorId = _cmd.VendorId;
            _saveEntityRef.SavedFileName = _cmd.SavedFileName;

            if (_saveEntityRef.Id == Guid.Empty)
                await DbContext.AddAsync(_saveEntityRef);
            else
                await Task.Run(() => { DbContext.Update(_saveEntityRef); });

            _result.Id = _saveEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _saveEntityRef = context.VendorAttachments
                .SingleOrDefault(p => p.Id == _cmd.VendorAttachmentId);

            return !_cmd.VendorId.Equals(Guid.Empty);
        }
    }

    public class VendorAttachmentSaveCommandModel
    {
        public Guid? VendorAttachmentId { get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string SavedFileName { get; set; }

        public Guid VendorId { get; set; }
    }
}
