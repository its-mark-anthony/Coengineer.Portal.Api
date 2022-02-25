using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProcurementsQuery : DbQueryBase<Procurement, ProcurementsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetProcurementsQuery(
            AdministrationDbContext context,
            Request<ProcurementsCriteria> dbRequest)
                : base(context.UserContext, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Procurement>> PerformQueryAsync()
        {
            var query = _context.Procurements
                .ConditionalInclude(() => Criteria.IncludeDetails,
                    procurement => procurement.ProcurementItems)
                .ConditionalInclude(() => Criteria.IncludeDetails,
                    procurement => procurement.Delivery)
                .ConditionalInclude(() => Criteria.IncludeDetails,
                    procurement => procurement.Vendor)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    procurement => procurement.Id.Equals(Criteria.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(Criteria.OrderNo) ||
                    !string.IsNullOrWhiteSpace(Criteria.Description),
                    (Criteria.OrderNo, contract => contract.OrderNo),
                    (Criteria.Description, contract => contract.Description))
                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    procurement => procurement.EntityType.Equals(Criteria.EntityType.Value))
                .WherePropertyExists(Criteria.EntityIds,
                    (source => source.EntityId, targetId => targetId))

                .IncludeOrderByCollection(
                    new OrderByCollection<Procurement>(
                        SortOrder.Descending,
                        entity => entity.CreatedOn,
                        entity => entity.OrderNo));

            return await Task.Run(() => query);
        }
    }
}
