using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimeoffUpdateCommand : 
        IDbCommand2<TimeoffUpdateCommandModel, IdResponseDto> { }

    public class TimeoffUpdateCommand : 
        DbCommandBase2<TimeoffUpdateCommandModel, IdResponseDto>,
        ITimeoffUpdateCommand
    {
        private readonly IMapper _mapper;
        private TimeoffRange _timeoffRange;

        public TimeoffUpdateCommand(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext, dbContext.UserContext)
        { _mapper = mapper; }

        protected override async Task BuildCommandAsync()
        {
            // If Date is changed
            if (_timeoffRange.StartDate != _cmd.StartDate ||
                _timeoffRange.EndDate != _cmd.EndDate)
            {
                // Remove existing Timeoffs
                DbContext.RemoveRange(_timeoffRange.Timeoffs);

                // Add new timeoffs
                var betweenDates = NodatimeUtility.GetDatesInBetween(_cmd.StartDate, _cmd.EndDate);
                _timeoffRange.Timeoffs = betweenDates.Select(date => new Timeoff()
                {
                    TimeoffRangeId = _timeoffRange.Id,
                    Type = _cmd.Type,
                    Range = _cmd.Range,
                    DateEntry = date,
                    Comment = _cmd.Comment,
                }).ToList();
            }

            _timeoffRange.StartDate = _cmd.StartDate;
            _timeoffRange.EndDate = _cmd.EndDate;

            await Task.Run(() => { DbContext.Update(_timeoffRange); });
            _result.Id = _timeoffRange.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _timeoffRange = context.TimeoffRanges
                .Include(range => range.Timeoffs)
                .Include(range => range.ApprovalHistories)
                .Where(range => range.Id == _cmd.TimeoffRangeId)
                .FirstOrDefault();

            if (_timeoffRange != null)
            {
                // Validate Status
                if (_timeoffRange.ApprovalStatus != ApprovalStatus.WaitingForApproval &&
                    _timeoffRange.ApprovalStatus != ApprovalStatus.Rejected)
                {
                    _errorMessages.Add(Resource.GetString(
                            TimeoffResource.TimeoffApprovalError,
                            _timeoffRange.ApprovalStatus));
                    return false;
                }

                // Validate Overlap
                var betweenDates = NodatimeUtility.GetDatesInBetween(_cmd.StartDate, _cmd.EndDate);
                var overlappedTimeoffs = context.TimeoffRanges
                    .Include(entity => entity.Timeoffs)
                    .Where(range => range.UserId == _timeoffRange.UserId &&
                           range.Id != _timeoffRange.Id)
                    .Where(range => range.Timeoffs.Any(timeoff => betweenDates.Contains(timeoff.DateEntry)))
                    .AsEnumerable();

                if (overlappedTimeoffs.Any())
                {
                    _errorMessages.Add(Resource.GetString(TimeoffResource.TimeoffOverlap));
                    return false;
                }
            }

            return !Equals(_timeoffRange, null) && _cmd.TimeoffRangeId != Guid.Empty;
        }
    }

    public class TimeoffUpdateCommandModel
    {
        public Guid TimeoffRangeId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public string Comment { get; set; }
    }
}
