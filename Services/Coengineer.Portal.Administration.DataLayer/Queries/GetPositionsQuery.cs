using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetPositionsQuery : DbQueryBase<Position, PositionsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetPositionsQuery(
            AdministrationDbContext context,
            Request<PositionsCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Position>> PerformQueryAsync()
        {
            var query = _context.Positions
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    module => module.Id == Criteria.Id.Value);

            return await Task.Run(() => query);
        }
    }
}
