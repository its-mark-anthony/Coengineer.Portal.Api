using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class UpdateTimesheetEntryCommand : DbCommandBase<TimesheetEntry>
    {
        private readonly TimesheetEntry _payload;
        private readonly TimesheetsDbContext _context;

        public UpdateTimesheetEntryCommand(TimesheetEntry payload, TimesheetsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetEntry>> PerformCommandAsync()
        {
            var updatedResult = _context.TimesheetEntries.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resource.GetString(TimesheetResource.TimesheetEntryUpdateError));

            return DbResult<TimesheetEntry>.Success(updatedResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
