using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceStatusHistoryCreateCommand :
        IDbCommand2<InvoiceStatusHistoryCreateCommandModel, IdResponseDto>
    { }

    public class InvoiceStatusHistoryCreateCommand :
        DbCommandBase2<InvoiceStatusHistoryCreateCommandModel, IdResponseDto>,
        IInvoiceStatusHistoryCreateCommand
    {
        private InvoiceStatusHistory _createEntityRef;

        public InvoiceStatusHistoryCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new InvoiceStatusHistory()
            {
                Status = _cmd.Status,
                Remarks = _cmd.Remarks,
                InvoiceId = _cmd.InvoiceId,
                Type = _cmd.Type
            };

            await DbContext.AddAsync(_createEntityRef);

            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var procurement = context.Invoices
                .FirstOrDefault(entity => entity.Id == _cmd.InvoiceId);

            return procurement != null &&
                !_cmd.InvoiceId.Equals(Guid.Empty);
        }
    }

    public class InvoiceStatusHistoryCreateCommandModel
    {
        public Guid InvoiceId { get; set; }
        public InvoiceStatus Status { get; set; }
        public CreationType Type { get; set; } = CreationType.Manual;
        public string Remarks { get; set; }
    }
}
