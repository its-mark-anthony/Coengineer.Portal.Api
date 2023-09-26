using System;
using System.Collections.Generic;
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
    public interface ITimesheetEntrySaveCommand : 
        IDbCommand2<TimesheetSaveCommandModel, IdResponseDto> { }

    public class TimesheetEntrySaveCommand : 
        DbCommandBase2<TimesheetSaveCommandModel, IdResponseDto>,
        ITimesheetEntrySaveCommand
    {
        private Timesheet _timesheet;

        public TimesheetEntrySaveCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            _timesheet ??= new Timesheet();
            _timesheet.TimesheetDailies ??= new List<TimesheetDaily>();

            if (_timesheet.Id == Guid.Empty)
            {
                _timesheet.UserId = UserContext.UserId;
                _timesheet.TenantId = UserContext.TenantId;
                _timesheet.CompanyId = UserContext.CompanyId;
            }

            _timesheet.DateFrom = _cmd.DateFrom;
            _timesheet.DateTo = _cmd.DateTo;

            _timesheet.TimesheetDailies = _timesheet.TimesheetDailies.Select(mainDaily =>
            {
                //Update found dailies
                var foundDaily = _cmd.TimesheetDailies
                    .SingleOrDefault(dailyModel => dailyModel.Id == mainDaily.Id ||
                                     dailyModel.DateEntry == mainDaily.DateEntry);
                if (foundDaily != null)
                {
                    // Update found entries
                    mainDaily.TimesheetEntries = mainDaily.TimesheetEntries.Select(mainEntry =>
                    {
                        var foundEntry = foundDaily.TimesheetEntries
                            .SingleOrDefault(entryModel => entryModel.Id == mainEntry.Id);
                        if (foundEntry != null)
                        {
                            mainEntry.TimeIn = foundEntry.TimeIn;
                            mainEntry.TimeOut = foundEntry.TimeOut;
                            mainEntry.TaskId = foundEntry.TaskId;
                            mainEntry.BillingType = foundEntry.BillingType;
                            mainEntry.Comment = foundEntry.Comment;
                        }

                        return mainEntry;
                    }).ToList();

                    // Remove not found entries
                    var removeEntries = mainDaily.TimesheetEntries
                        .Where(mainEntry => !foundDaily.TimesheetEntries
                            .Any(entryModel => entryModel.Id.Equals(mainEntry.Id)));
                    if (!removeEntries.IsNullOrEmpty())
                        context.RemoveRange(removeEntries);

                    // Add new entries
                    var newEntries = foundDaily.TimesheetEntries
                        .Where(entryModel => !entryModel.Id.HasValue || entryModel.Id.Equals(Guid.Empty));
                    foreach (var entry in newEntries)
                    {
                        mainDaily.TimesheetEntries.Add(new TimesheetEntry()
                        {
                            TimesheetDailyId = mainDaily.Id,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                            TaskId = entry.TaskId,
                            BillingType = entry.BillingType,
                            Comment = entry.Comment,
                        });
                    }
                }
                return mainDaily;
            }).ToList();

            // Add new dailies (daily should only be one per day)
            var newDailies = _cmd.TimesheetDailies
                .Where(entryDaily => (!entryDaily.Id.HasValue || entryDaily.Id.Equals(Guid.Empty)) &&
                    !_timesheet.TimesheetDailies.Any(daily => daily.DateEntry == entryDaily.DateEntry));
            foreach (var daily in newDailies)
            {
                _timesheet.TimesheetDailies.Add(new TimesheetDaily()
                {
                    TimesheetId = _timesheet.Id,
                    DateEntry = daily.DateEntry,
                    TimesheetEntries = daily.TimesheetEntries
                        .Select(entry => new TimesheetEntry()
                        {
                            TimesheetDailyId = Guid.Empty,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                            TaskId = entry.TaskId,
                            BillingType = entry.BillingType,
                            Comment = entry.Comment,
                        }).ToList()
                });
            }

            await Task.Run(() =>
            {
                if (_timesheet.Id.Equals(Guid.Empty))
                    context.Add(_timesheet);
                else
                    context.UpdateRange(_timesheet);
            });

            _result.Id = _timesheet.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var timesheets = context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.ApprovalHistories)
                // Validate Timesheet date when creating new timesheet for user
                .ConditionalWhere(() => !_cmd.Id.HasValue,
                       timesheet => timesheet.DateFrom == _cmd.DateFrom &&
                       timesheet.DateTo == _cmd.DateTo &&
                       timesheet.UserId == UserContext.UserId)
                // Validate Timesheet Id when updating 
                .ConditionalWhere(() => _cmd.Id.HasValue,
                       timesheet => timesheet.Id == _cmd.Id)
                .AsEnumerable();

            // Validate User Account
            var inActiveUser = context.Users
                .AsNoTracking()
                .Any(user => user.Id == UserContext.UserId &&
                     user.IsActive == false);
            if (inActiveUser)
            {
                _errorMessages.Add(Resource.GetString(CoreResource.DeactivatedUserActionRequest));
                return false;
            }

            _timesheet = timesheets.FirstOrDefault();
            if (_timesheet != null && !(_timesheet.Status == ApprovalStatus.Drafted ||
                _timesheet.Status == ApprovalStatus.Reopened))
            {
                _errorMessages.Add($"Cannot save timesheet that is not drafter or reopened. " +
                    $"From: {_timesheet.DateFrom.GetDateStringByFormat("{0:MMM dd yyyy}")} " +
                    $"To: {_timesheet.DateTo.GetDateStringByFormat("{0:MMM dd yyyy}")}. Kindly check again.");
                return false;
            }

            return timesheets.Count() < 2;
        }
    }

    public class TimesheetSaveCommandModel
    {
        public Guid? Id { get; set; }

        public Instant DateFrom => TimesheetDailies
                    .OrderBy(daily => daily.DateEntry)
                    .Select(daily => daily.DateEntry)
                    .FirstOrDefault();

        public Instant DateTo => TimesheetDailies
                    .OrderByDescending(daily => daily.DateEntry)
                    .Select(daily => daily.DateEntry)
                    .FirstOrDefault();

        public IEnumerable<TimesheetSaveDailyModel> TimesheetDailies { get; set; }
    }

    public class TimesheetSaveDailyModel
    {
        public Guid? Id { get; set; }

        public Instant DateEntry { get; set; }

        public IEnumerable<TimesheetSaveEntryModel> TimesheetEntries { get; set; }
    }

    public class TimesheetSaveEntryModel
    {
        public Guid? Id { get; set; }

        public LocalTime? TimeIn { get; set; }

        public LocalTime? TimeOut { get; set; }

        public Guid? TaskId { get; set; }

        public BillingType BillingType { get; set; }

        public string Comment { get; set; }
    }
}
