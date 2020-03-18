using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetEntryCommand : DbCommandBase<TimesheetEntry>
    {
        private readonly Guid _id;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetEntryCommand(Guid id, TimesheetsDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetEntry>> PerformCommandAsync()
        {
            var entityForDeletion = _context.TimesheetEntries.FirstOrDefaultAsync(timesheetEntry => timesheetEntry.Id == _id);
            entityForDeletion.Result.IsDeleted = true;
            var resultEntity = _context.TimesheetEntries.Update(entityForDeletion.Result);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resources.TimesheetEntryDeletionError);

            return DbResult<TimesheetEntry>.Success(resultEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
