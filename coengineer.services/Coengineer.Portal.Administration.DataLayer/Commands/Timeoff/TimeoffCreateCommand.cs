using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimeoffCreateCommand : 
        IDbCommand2<TimeoffCreateCommandModel, IdResponseDto> { }

    public class TimeoffCreateCommand : 
        DbCommandBase2<TimeoffCreateCommandModel, IdResponseDto>,
        ITimeoffCreateCommand
    {
        private TimeoffRange _timeoffRange;

        public TimeoffCreateCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            // Add new timeoffs
            _timeoffRange = new TimeoffRange();

            var betweenDates = NodatimeUtility.GetDatesInBetween(_cmd.StartDate, _cmd.EndDate);
            _timeoffRange.Timeoffs = betweenDates.Select(date => new Timeoff()
            {
                TimeoffRangeId = _timeoffRange.Id,
                Type = _cmd.Type,
                Range = _cmd.Range,
                DateEntry = date,
                Comment = _cmd.Comment,
                Reference = $"{GlobalConstants.TimeOffReferencePrefix}-{NodatimeUtility.GetTimestampNow()}",
            }).ToList();

            _timeoffRange.StartDate = _cmd.StartDate;
            _timeoffRange.EndDate = _cmd.EndDate;
            _timeoffRange.Reference = $"{GlobalConstants.TimeOffRangeReferencePrefix}-{NodatimeUtility.GetTimestampNow()}";

            await Task.Run(() => { DbContext.AddAsync(_timeoffRange); });
            _result.Id = _timeoffRange.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            // Validate Overlap
            var betweenDates = NodatimeUtility.GetDatesInBetween(_cmd.StartDate, _cmd.EndDate);
            var overlappedTimeoffs = context.TimeoffRanges
                .Include(entity => entity.Timeoffs)
                .Include(entity => entity.ApprovalHistories)
                .Where(range => range.UserId == _cmd.UserId)
                .Where(range => range.Timeoffs.Any(timeoff => betweenDates.Contains(timeoff.DateEntry)))
                .AsEnumerable();

            if (overlappedTimeoffs.Any(timeoff => timeoff.ApprovalStatus != ApprovalStatus.Cancelled))
            {
                _errorMessages.Add(Resource.GetString(CoreResource.TimeoffRangeOverlapped));
                return false;
            }

            return true;
        }
    }

    public class TimeoffCreateCommandModel
    {
        public Guid UserId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public string Comment { get; set; }
    }
}
