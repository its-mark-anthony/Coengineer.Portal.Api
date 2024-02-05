using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementStatusQuery :
        IDbQuery2<Procurement, ProcurementStatusCriteria>
    { }

    public class ProcurementStatusQuery :
        DbQueryBase2<Procurement, ProcurementStatusCriteria>,
        IProcurementStatusQuery
    {
        public ProcurementStatusQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {  }

        protected override IQueryable<Procurement> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Procurements.AsNoTracking()
                .Include(procurement => procurement.LineItems)
                .Include(procurement => procurement.ApprovalHistories)
                    .ThenInclude(history => history.ApprovalStatuses)
                .Include(procurement => procurement.StatusHistories)
                .Where(procurement => procurement.Id.Equals(_criteria.Id.Value));

            return query.Select(p => new Procurement
            {
                Id = p.Id,
                LineItems = p.LineItems,
                ApprovalHistories = p.ApprovalHistories,
                StatusHistories = p.StatusHistories,
            });
        }
    }

    public class ProcurementStatusCriteria : BaseFilterCriteria
    {
        public Guid ProcurementId { get; set; }
    }
}
