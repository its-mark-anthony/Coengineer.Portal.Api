using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetClientContractsQuery : DbQueryBase<ClientEngagementContract, ClientContractCriteria>
    {
        private readonly ProjectDbContext _context;
        public GetClientContractsQuery(
            ProjectDbContext context,
            Request<ClientContractCriteria> request)
            : base(context.UserContextService, request)
        {
            _context = context;
        }


        protected async override Task<IQueryable<ClientEngagementContract>> PerformQueryAsync()
        {
            var query = _context.ClientEngagementContracts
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
                    new OrderByCollection<ClientEngagementContract>(
                        SortOrder.Ascending,
                        contract => contract.ClientEngagement.CreatedOn));

            return await System.Threading.Tasks.Task.Run(() => query);
        }
    }
}
