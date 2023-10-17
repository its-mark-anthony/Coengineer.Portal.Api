using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimeoffListQuery :
        IDbQuery2<TimeoffDto, TimeoffListCriteria>
    { }

    public class TimeoffListQuery :
        DbQueryBase2<TimeoffDto, TimeoffListCriteria>,
        ITimeoffListQuery
    {
        public TimeoffListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimeoffDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Timeoffs
                .AsNoTracking()
                .Include(timeoff => timeoff.TimeoffRange)
                    .ThenInclude(range => range.ApprovalHistories)

                // Filter by Tenants
                .Where(t => t.TimeoffRange.TenantId == UserContext.TenantId)
                // Filter by Company
                .ConditionalWhere(() => !_criteria.ShowAllByTenant,
                    t => t.TimeoffRange.CompanyId == UserContext.CompanyId)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timeoff => timeoff.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.UserIds.IsNullOrEmpty(),
                    timeoff => _criteria.UserIds.Contains(timeoff.TimeoffRange.UserId))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Comment),
                    timeoff => timeoff.Comment.Contains(_criteria.Comment))
                .ConditionalWhere(() => _criteria.DateFrom.HasValue,
                    timeoff => timeoff.DateEntry >= _criteria.DateFrom)
                .ConditionalWhere(() => _criteria.DateTo.HasValue,
                    timeoff => timeoff.DateEntry <= _criteria.DateTo)
                .ConditionalWhere(() => !_criteria.Types.IsNullOrEmpty(),
                    timeoff => _criteria.Types.Contains(timeoff.Type))
                .ConditionalWhere(() => !_criteria.Ranges.IsNullOrEmpty(),
                    timeoff => _criteria.Ranges.Contains(timeoff.Range))
                .ConditionalWhere(() => _criteria.MinimumDate.HasValue
                        && _criteria.MaximumDate.HasValue,
                    timeoff => (timeoff.DateEntry >= _criteria.MinimumDate.Value
                            && timeoff.DateEntry <= _criteria.MaximumDate.Value)
                        || (timeoff.DateEntry >= _criteria.MinimumDate.Value
                            && timeoff.DateEntry <= _criteria.MaximumDate.Value))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    timeoff => timeoff.TimeoffRange.ApprovalHistories
                        .Where(history => 
                         history.BatchNumber == timeoff.TimeoffRange.ApprovalHistories.Max(entity => entity.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.EntityStatus)));

            var timeoffs = query
                .Select(timeoff => new TimeoffDto()
                {
                    Id = timeoff.Id,
                    UserId = timeoff.TimeoffRange.UserId,
                    Type = timeoff.Type,
                    Range = timeoff.Range,
                    DateEntry = timeoff.DateEntry,
                    Comment = timeoff.Comment,
                    DurationInHours = timeoff.DurationInHours,
                });

            return timeoffs
                .OrderByDescending(entity => entity.DateEntry);
        }
    }

    public class TimeoffListCriteria : BaseFilterCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public Instant? MinimumDate { get; set; }

        public Instant? MaximumDate { get; set; }

        public string Comment { get; set; }

        public bool ShowAllByTenant { get; set; }
    }
}
