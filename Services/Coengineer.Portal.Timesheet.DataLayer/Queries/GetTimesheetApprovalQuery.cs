using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetApprovalQuery : DbQueryBase<Timesheet, TimesheetsCriteria>
    {
        private readonly TimesheetDbContext _context;
        private readonly ApprovalPathSummaryListDto _approvalSummaries;

        public GetTimesheetApprovalQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto approvalSummaries)
            : base(request)
        {
            _context = context;
            _approvalSummaries = approvalSummaries;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var dbRequest = new DbRequest<TimesheetsCriteria>(Criteria);
            var mainQuery = new GetTimesheetsQuery(_context, dbRequest);
            var timesheetResponse = await mainQuery.ExecuteQueryAsync();
            if (timesheetResponse.Failed)
            {
                throw new Exception(timesheetResponse.ErrorMessage);
            }

            var timesheets = timesheetResponse.Result;

            // TODO: Create a common functionality for this expression
            if (_approvalSummaries != null)
            {
                Expression<Func<Timesheet, bool>> mergedExpression = default;
                foreach (var summary in _approvalSummaries.ApprovalPathSummaries)
                {
                    var parameter = Expression.Parameter(typeof(Timesheet), "entity");
                    var userIdExpression = Expression.Call(
                        Expression.Constant(summary.UserIds),
                        typeof(List<Guid>).GetMethod("Contains"),
                        Expression.Property(parameter, nameof(Timesheet.UserId)));
                    var sequenceNumberExpression = Expression.Equal(
                        Expression.Property(parameter, nameof(Timesheet.ApprovalSequenceNumber)),
                        Expression.Constant(summary.ApprovalOrderNumber, typeof(int)));

                    var lambdaExpression = Expression.Lambda<Func<Timesheet, bool>>(userIdExpression, parameter)
                        .AndAlso(Expression.Lambda<Func<Timesheet, bool>>(sequenceNumberExpression, parameter));

                    mergedExpression = Equals(mergedExpression, null) ?
                        lambdaExpression : mergedExpression.OrElse(lambdaExpression);
                }

                timesheets = timesheets.Where(mergedExpression);
            }

            return await Task.Run(() => timesheets);
        }
    }
}
