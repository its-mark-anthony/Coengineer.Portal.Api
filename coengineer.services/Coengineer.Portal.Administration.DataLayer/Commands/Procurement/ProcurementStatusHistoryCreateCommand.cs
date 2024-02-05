using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementStatusHistoryCreateCommand :
        IDbCommand2<ProcurementStatusHistoryCreateCommandModel, IdResponseDto>
    { }

    public class ProcurementStatusHistoryCreateCommand :
        DbCommandBase2<ProcurementStatusHistoryCreateCommandModel, IdResponseDto>,
        IProcurementStatusHistoryCreateCommand
    {
        private ProcurementStatusHistory _createEntityRef;

        public ProcurementStatusHistoryCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ProcurementStatusHistory()
            {
                Status = _cmd.Status,
                Remarks = _cmd.Remarks,
                ProcurementId = _cmd.ProcurementId,
                Type = _cmd.Type
            };

            await DbContext.AddAsync(_createEntityRef);

            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var procurement = context.Procurements
                .FirstOrDefault(entity => entity.Id == _cmd.ProcurementId);

            return procurement != null &&
                !_cmd.ProcurementId.Equals(Guid.Empty);
        }
    }

    public class ProcurementStatusHistoryCreateCommandModel
    {
        public Guid ProcurementId { get; set; }
        public ProcurementStatus Status { get; set; }
        public CreationType Type { get; set; } = CreationType.Manual;
        public string Remarks { get; set; }
    }
}
