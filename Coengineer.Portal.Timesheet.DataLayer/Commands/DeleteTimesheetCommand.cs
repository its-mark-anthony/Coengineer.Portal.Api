using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetCommand : DbCommandBase<Timesheet>
    {
        private readonly Timesheet _payload;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetCommand(Timesheet payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Timesheet>> PerformCommandAsync()
        {
            var deletedEntity = _context.Timesheets.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Timesheet>.Error(Resource.GetString(TimesheetResource.TimesheetDeletionError));

            return DbResult<Timesheet>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
