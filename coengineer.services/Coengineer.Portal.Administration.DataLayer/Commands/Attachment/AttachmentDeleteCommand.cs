using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IAttachmentDeleteCommand : 
        IDbCommand2<AttachmentDeleteCommandModel> { }

    public class AttachmentDeleteCommand : 
        DbCommandBase2<AttachmentDeleteCommandModel>,
        IAttachmentDeleteCommand
    {
        private Attachment _attachment;

        public AttachmentDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_attachment));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _attachment = context.Attachments
                .SingleOrDefault(attachment => attachment.Id == _cmd.AttachmentId);

            return !Equals(_attachment, null) &&
                !Equals(_cmd.AttachmentId, Guid.Empty);
        }
    }

    public class AttachmentDeleteCommandModel
    {
        public Guid AttachmentId { get; set; }
    }
}
