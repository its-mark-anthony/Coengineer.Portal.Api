using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementRequestorPatchCommand : 
        IDbCommand2<ProcurementRequestorPatchCommandModel, Procurement> { }

    public class ProcurementRequestorPatchCommand : 
        DbCommandBase2<ProcurementRequestorPatchCommandModel, Procurement>,
        IProcurementRequestorPatchCommand
    {
        private Procurement _procurement;

        public ProcurementRequestorPatchCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            if (!_procurement.Requestors.IsNullOrEmpty())
                DbContext.RemoveRange(_procurement.Requestors);

            _procurement.Requestors = !_cmd.RequestorUserIds.IsNullOrEmpty() ?
                _cmd.RequestorUserIds.Select(userId => new ProcurementRequestor()
                {
                    UserId = userId,
                }).ToList() : null;

            await Task.Run(() => { DbContext.UpdateRange(_procurement); });

            _result = _procurement;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _procurement = context.Procurements
                .Include(p => p.StatusHistories)
                .Include(entity => entity.Requestors)
                .Where(p => p.Id == _cmd.ProcurementId)
                .FirstOrDefault();

            return !Equals(_procurement, null) && _procurement.Id != Guid.Empty;
        }
    }

    public class ProcurementRequestorPatchCommandModel
    {
        public Guid ProcurementId { get; set; }
        public IEnumerable<Guid> RequestorUserIds { get; set; }
    }
}
