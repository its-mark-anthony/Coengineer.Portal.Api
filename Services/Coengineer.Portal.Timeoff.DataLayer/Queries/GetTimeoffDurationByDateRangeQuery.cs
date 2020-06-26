using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffDurationByDateRangeQuery
    {
        private readonly TimeoffDbContext _context;
        private readonly Guid _userId;
        private readonly Instant _dateFrom;
        private readonly Instant _dateTo;

        public GetTimeoffDurationByDateRangeQuery(
            TimeoffDbContext context,
            Guid userId,
            Instant dateFrom,
            Instant dateTo)
        {
            _context = context;
            _userId = userId;
            _dateFrom = dateFrom;
            _dateTo = dateTo;
        }

        public async Task<decimal> PerformQueryAsync()
        {
            var selectedDates = Enumerable
                .Range(0, int.MaxValue)
                .Select(index => _dateFrom.Plus(Duration.FromDays(index)))
                .TakeWhile(date => date <= _dateTo)
                .Where(date => !(date.DayOfWeek() == IsoDayOfWeek.Saturday || date.DayOfWeek() == IsoDayOfWeek.Sunday));

            var hours = 0m;
            foreach (var date in selectedDates)
            {
                var timeoffs = await _context.Timeoffs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(timeoff => (date >= timeoff.DateFrom
                        && date <= timeoff.DateTo)
                        && timeoff.UserId == _userId
                        && timeoff.Status == ApprovalStatus.Approved);
                if (timeoffs == null)
                    continue;

                hours += timeoffs.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                    timeoffs.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0;
            }
                
            return hours;
        }
    }
}
