using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProcurementItemsQuery : DbQueryBase<ProcurementItem, ProcurementItemsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetProcurementItemsQuery(
            AdministrationDbContext context,
            Request<ProcurementItemsCriteria> dbRequest)
                : base(context.UserContext, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ProcurementItem>> PerformQueryAsync()
        {
            var query = _context.ProcurementItems
                .ConditionalWhere(() => Criteria.ProcurementId.HasValue,
                    details => details.ProcurementId.Equals(Criteria.ProcurementId))
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    details => details.Id.Equals(Criteria.Id))
                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId));

            return await Task.Run(() => query);
        }
    }
}
