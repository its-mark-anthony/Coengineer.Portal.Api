using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IAttachmentSaveCommand :
        IDbCommand2<AttachmentSaveCommandModel, AttachmentDto>
    { }

    public class AttachmentSaveCommand :
        DbCommandBase2<AttachmentSaveCommandModel, AttachmentDto>,
        IAttachmentSaveCommand
    {
        private Attachment _saveEntityRef;

        public AttachmentSaveCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _saveEntityRef ??= new Attachment();

            _saveEntityRef.FileName = _cmd.FileName;
            _saveEntityRef.FileUrl = _cmd.FileUrl;
            _saveEntityRef.EntityId = _cmd.EntityId;
            _saveEntityRef.EntityType = _cmd.EntityType;
            _saveEntityRef.SavedFileName = _cmd.SavedFileName;

            if (_saveEntityRef.Id == Guid.Empty)
                await DbContext.AddAsync(_saveEntityRef);
            else
                await Task.Run(() => { DbContext.Update(_saveEntityRef); });

            _result = AttachmentMapping.MapToAttachmentDto(_saveEntityRef);
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _saveEntityRef = context.Attachments
                .SingleOrDefault(attachment => attachment.Id == _cmd.AttachmentId);

            return !_cmd.EntityId.Equals(Guid.Empty);
        }
    }

    public class AttachmentSaveCommandModel
    {
        public Guid? AttachmentId { get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public Guid EntityId { get; set; }

        public AttachmentEntityType EntityType { get; set; }

        public string SavedFileName { get; set; }
    }
}
