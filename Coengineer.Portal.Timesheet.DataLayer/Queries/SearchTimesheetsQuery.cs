using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class SearchTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public SearchTimesheetsQuery(DbRequest request, TimesheetsDbContext context)
        {
            _request = request;
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            // @deprecated: Create other method for getting all the items by range and use the expression builder.
            // Checkout the code on how to implement the builder in User GetUserIdentityAsync()

            //var searchItem =  ((string)_request.SearchQueries.GetRawText()).DeserializeEntity<Dictionary<string, LocalDateTime>>();
            //var dateFrom = searchItem.FirstOrDefault(item => item.Key == nameof(Timesheet.DateFrom).ToCamelCase()).Value;
            //var dateTo = searchItem.FirstOrDefault(item => item.Key == nameof(Timesheet.DateTo).ToCamelCase()).Value;

            //return await Task.Run(() =>
            //    _context.Timesheets
            //        .AsQueryable()
            //        .Where(timesheet => timesheet.DateFrom == dateFrom || timesheet.DateTo == dateTo)
            //        .Include(timesheet => timesheet.TimesheetDailies)
            //            .ThenInclude(daily => daily.TimesheetEntries)
            //        .Include(timesheet => timesheet.TimesheetApprovalHistories)
            //        .AsNoTracking()
            //);

            return await Task.Run(() =>
                _context.Timesheets.AsQueryable()
            ); ;
        }
    }
}
