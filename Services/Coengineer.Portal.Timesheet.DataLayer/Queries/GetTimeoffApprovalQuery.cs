using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimeoffApprovalQuery : DbQueryBase<Timeoff, TimeoffsCriteria>
    {
        private readonly TimesheetDbContext _context;
        private readonly ApprovalPathSummaryListDto _approvalSummaries;

        public GetTimeoffApprovalQuery(
            TimesheetDbContext context,
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto approvalSummaries = null)
                : base(request)
        {
            _context = context;
            _approvalSummaries = approvalSummaries;
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            var dbRequest = new DbRequest<TimeoffsCriteria>(Criteria);
            var mainQuery = new GetTimeoffsQuery(_context, dbRequest);
            var timeoffResponse = await mainQuery.ExecuteQueryAsync();
            if (timeoffResponse.Failed)
            {
                throw new Exception(timeoffResponse.ErrorMessage);
            }

            var timeoffs = timeoffResponse.Result;

            // TODO: Create a common functionality for this expression
            if (_approvalSummaries != null)
            {
                Expression<Func<Timeoff, bool>> mergedExpression = default;
                foreach (var summary in _approvalSummaries.ApprovalPathSummaries)
                {
                    var parameter = Expression.Parameter(typeof(Timeoff), "entity");
                    var userIdExpression = Expression.Call(
                        Expression.Constant(summary.UserIds),
                        typeof(List<Guid>).GetMethod("Contains"),
                        Expression.Property(parameter, nameof(Timeoff.UserId)));
                    var sequenceNumberExpression = Expression.Equal(
                        Expression.Property(parameter, nameof(Timeoff.ApprovalSequenceNumber)),
                        Expression.Constant(summary.ApprovalOrderNumber, typeof(int)));

                    var lambdaExpression = Expression.Lambda<Func<Timeoff, bool>>(userIdExpression, parameter)
                        .AndAlso(Expression.Lambda<Func<Timeoff, bool>>(sequenceNumberExpression, parameter));

                    mergedExpression = Equals(mergedExpression, null) ?
                        lambdaExpression : mergedExpression.OrElse(lambdaExpression);
                }

                timeoffs = timeoffs.Where(mergedExpression);
            }

            return await Task.Run(() => timeoffs);
        }
    }
}
