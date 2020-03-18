using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetCommand : DbCommandBase<Timesheet>
    {
        private readonly Guid _id;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetCommand(Guid id, TimesheetsDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<DbResult<Timesheet>> PerformCommandAsync()
        {
            var entityForDeletion = _context.Timesheets.FirstOrDefaultAsync(timesheet => timesheet.Id == _id);
            entityForDeletion.Result.IsDeleted = true;
            var resultEntity = _context.Timesheets.Update(entityForDeletion.Result);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Timesheet>.Error(Resources.TimesheetDeletionError);

            return DbResult<Timesheet>.Success(resultEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
