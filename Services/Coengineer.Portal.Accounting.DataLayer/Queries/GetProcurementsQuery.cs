using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Accounting.DataLayer
{
    public class GetProcurementsQuery : DbQueryBase<Procurement, ProcurementsCriteria>
    {
        private readonly AccountingDbContext _context;

        public GetProcurementsQuery(
            AccountingDbContext context,
            Request<ProcurementsCriteria> dbRequest)
                : base(context.UserContext, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Procurement>> PerformQueryAsync()
        {
            var query = _context.Procurements
                .ConditionalInclude(() => Criteria.IncludeDetails,
                    procurement => procurement.ProcurementDetails)
                .ConditionalInclude(() => Criteria.IncludeDetails,
                    procurement => procurement.Delivery)
                .ConditionalInclude(() => Criteria.IncludeDetails,
                    procurement => procurement.Vendor)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    history => history.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    history => history.EntityType.Equals(Criteria.EntityType.Value))
                .WherePropertyExists(Criteria.EntityIds,
                    (source => source.EntityId, targetId => targetId));

            return await Task.Run(() => query);
        }
    }
}
