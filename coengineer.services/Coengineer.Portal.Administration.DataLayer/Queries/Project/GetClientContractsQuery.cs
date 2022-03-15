using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetClientContractsQuery : DbQueryBase<ProjectClientEngagementContract, ProjectClientContractCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetClientContractsQuery(
            AdministrationDbContext context,
            Request<ProjectClientContractCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }


        protected async override Task<IQueryable<ProjectClientEngagementContract>> PerformQueryAsync()
        {
            var query = _context.ProjectClientEngagementContracts
                .Include(contract => contract.ClientEngagement)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    contract => contract.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    contract => contract.ClientEngagement.ProjectId.Equals(Criteria.ProjectId.Value))
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    contract => Criteria.Statuses.Contains(contract.Status))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(Criteria.ReferenceNo) ||
                    !string.IsNullOrWhiteSpace(Criteria.Description),
                    (Criteria.ReferenceNo, contract => contract.ReferenceNo),
                    (Criteria.Description, contract => contract.Description))

                .IncludeOrderByCollection(
                    new OrderByCollection<ProjectClientEngagementContract>(
                        SortOrder.Ascending,
                        contract => contract.ClientEngagement.CreatedOn));

            return await System.Threading.Tasks.Task.Run(() => query);
        }
    }
}
