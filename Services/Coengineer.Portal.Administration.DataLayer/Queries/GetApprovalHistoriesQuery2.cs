using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalHistoriesQuery2 : DbQueryBase<ApprovalHistory, ApprovalHistoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalHistoriesQuery2(
            AdministrationDbContext context,
            Request<ApprovalHistoriesCriteria> dbRequest)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            var query = _context.ApprovalHistories
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    history => history.UserId.Equals(Criteria.UserId.Value))
                .ConditionalWhere(() => Criteria.ModuleCode.HasValue,
                    history => history.ModuleCode.Equals(Criteria.ModuleCode.Value))
                .ConditionalWhere(() => Criteria.EntityId.HasValue,
                    history => history.EntityId.Equals(Criteria.EntityId.Value));

            if (Criteria.LatestHistoryOnly)
            {
                var laterHistory = query
                    .OrderByDescending(history => history.CreatedOn)
                    .OrderByDescending(history => history.BatchNumber)
                    .FirstOrDefault();
                return new List<ApprovalHistory>() { laterHistory }.AsQueryable();
            }
            return await Task.Run(() => query);
        }
    }
}
