using System;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class UpdateTimesheetDailyCommand : DbCommandBase<TimesheetDaily>
    {
        private readonly TimesheetDaily _payload;
        private readonly TimesheetsDbContext _context;

        public UpdateTimesheetDailyCommand(TimesheetDaily payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetDaily>> PerformCommandAsync()
        {
            var updatedResult = _context.TimesheetDailies.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resource.GetString(TimesheetResource.TimesheetDailyUpdateError));

            return DbResult<TimesheetDaily>.Success(updatedResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
