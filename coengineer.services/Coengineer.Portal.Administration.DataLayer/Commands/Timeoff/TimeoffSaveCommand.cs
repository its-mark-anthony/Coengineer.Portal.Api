using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimeoffSaveCommand : 
        IDbCommand2<TimeoffSaveCommandModel, TimeoffRange> { }

    public class TimeoffSaveCommand : 
        DbCommandBase2<TimeoffSaveCommandModel, TimeoffRange>,
        ITimeoffSaveCommand
    {
        private TimeoffRange _timeoffRange;

        public TimeoffSaveCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            // Add new timeoffs
            _timeoffRange ??= new TimeoffRange();

            // Remove existing Timeoffs
            if (_timeoffRange.Id != Guid.Empty)
                DbContext.RemoveRange(_timeoffRange.Timeoffs);

            // Add new timeoffs
            var betweenDates = NodatimeUtility.GetDatesInBetween(_cmd.StartDate, _cmd.EndDate, _cmd.includeWeekend);
            _timeoffRange.Timeoffs = betweenDates.Select(date => new Timeoff()
            {
                TimeoffRangeId = _timeoffRange.Id,
                Type = _cmd.Type,
                Range = _cmd.Range,
                DateEntry = date,
                Comment = _cmd.Comment,
            }).ToList();

            _timeoffRange.StartDate = _cmd.StartDate;
            _timeoffRange.EndDate = _cmd.EndDate;
            _timeoffRange.IncludeWeekend = _cmd.includeWeekend;

            if (_timeoffRange.Id != Guid.Empty)
                await Task.Run(() => { DbContext.Update(_timeoffRange); });
            else
            {
                _timeoffRange.Reference = $"{GlobalConstants.TimeOffRangeReferencePrefix}-{CommonUtility.GetTimeStampHashCode()}";
                await Task.Run(() => { DbContext.AddAsync(_timeoffRange); });
            }

            _result = _timeoffRange;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            if (_cmd.TimeoffRangeId.HasValue)
                _timeoffRange = context.TimeoffRanges
                    .Include(range => range.Timeoffs)
                    .Include(range => range.ApprovalHistories)
                    .Include(range => range.Attachments)
                    .Where(range => range.Id == _cmd.TimeoffRangeId)
                    .FirstOrDefault();

            if (_timeoffRange != null)
            {
                // Validate Status
                if (!_timeoffRange.CanUpdate)
                {
                    _errorMessages.Add(Resource.GetString(
                            CoreResource.TimeoffUpdateError,
                            _timeoffRange.ApprovalStatus));
                    return false;
                }

                _cmd.UserId = _timeoffRange.UserId;
            }

            // Check ApprovalPath of User
            var userModuleApprovals = context.EntityModuleApprovalPaths
                .AsNoTracking()
                .SingleOrDefault(entity => entity.TargetEntityType == EntityType.Timeoff &&
                                 entity.EntityType == EntityType.User &&
                                 entity.EntityId.Equals(_cmd.UserId));
            if (userModuleApprovals == null)
            {
                _errorMessages.Add(Resource.GetString(CoreResource.InvalidRequestOnNoApprovalPath));
                return false;
            }

            // Validate Timeoffs to assign (throw error when no timeoff is to be saved)
            var betweenDates = NodatimeUtility.GetDatesInBetween(_cmd.StartDate, _cmd.EndDate, _cmd.includeWeekend);
            if (!betweenDates.Any())
            {
                _errorMessages.Add(Resource.GetString(CoreResource.SaveEntityError));
                return false;
            }

            // Validate User Account
            var inActiveUser = context.Users
                .Any(user => user.Id == UserContext.UserId &&
                     user.IsActive == false);
            if (inActiveUser)
            {
                _errorMessages.Add(Resource.GetString(CoreResource.DeactivatedUserActionRequest));
                return false;
            }

            // Validate Overlap
            var overlappedTimeoffs = context.TimeoffRanges
                .Include(entity => entity.Timeoffs)
                .Include(entity => entity.ApprovalHistories)
                .ConditionalWhere(() => !Equals(_timeoffRange, null),
                    range => range.UserId == _timeoffRange.UserId && range.Id != _timeoffRange.Id)
                .ConditionalWhere(() => Equals(_timeoffRange, null),
                    range => range.UserId == _cmd.UserId)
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

    public class TimeoffSaveCommandModel
    {
        public Guid? TimeoffRangeId { get; set; }

        public Guid UserId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public bool includeWeekend { get; set; }

        public string Comment { get; set; }
    }
}
