using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproversQuery : DbQueryBase<Approver, ApproversCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApproversQuery(
            AdministrationDbContext context,
            DbRequest<ApproversCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            var query = _context.Approvers
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    approver => approver.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    approver => approver.UserId.Equals(Criteria.UserId))
                .ConditionalInclude(() => Criteria.IncludeUser,
                    approver => approver.User)
                .AsNoTracking();

            return await Task.Run(() => query);
        }
    }
}
