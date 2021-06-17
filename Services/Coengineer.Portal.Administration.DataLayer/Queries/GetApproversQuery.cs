using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproversQuery : DbQueryBase<Approver, ApproversCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApproversQuery(
            AdministrationDbContext context,
            Request<ApproversCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            // TODO(apascual):
            // Approver table should be removed, since we can get all the
            // approvers based on user roles and permissions.

            var query = _context.Approvers
                .Include(approver => approver.User)
                .ConditionalWhere(() => Criteria.ActiveUsersOnly,
                    entity => entity.User.Status == ActivationStatus.Active)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    approver => approver.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    approver => Criteria.Ids.Contains(approver.Id))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    approver => approver.UserId.Equals(Criteria.UserId))
                .AsNoTracking();

            return await Task.Run(() => query);
        }
    }
}
