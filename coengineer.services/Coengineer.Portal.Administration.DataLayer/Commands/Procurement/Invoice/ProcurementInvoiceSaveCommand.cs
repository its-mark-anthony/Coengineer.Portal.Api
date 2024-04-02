using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementInvoiceSaveCommand :
        IDbCommand2<ProcurementInvoiceSaveCommandModel, IdResponseDto>
    { }

    public class ProcurementInvoiceSaveCommand :
        DbCommandBase2<ProcurementInvoiceSaveCommandModel, IdResponseDto>,
        IProcurementInvoiceSaveCommand
    {
        private ProcurementInvoice _saveEntityRef;

        public ProcurementInvoiceSaveCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _saveEntityRef ??= new ProcurementInvoice();

            _saveEntityRef.FileName = _cmd.FileName;
            _saveEntityRef.FileUrl = _cmd.FileUrl;
            _saveEntityRef.ProcurementId = _cmd.ProcurementId;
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

            _saveEntityRef = context.ProcurementInvoices
                .SingleOrDefault(attachment => attachment.Id == _cmd.ProcurementInvoiceId);

            return !_cmd.ProcurementId.Equals(Guid.Empty);
        }
    }

    public class ProcurementInvoiceSaveCommandModel
    {
        public Guid? ProcurementInvoiceId { get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string SavedFileName { get; set; }

        public Guid ProcurementId { get; set; }
    }
}
