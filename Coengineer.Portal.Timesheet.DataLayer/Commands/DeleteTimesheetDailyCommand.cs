using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class DeleteTimesheetDailyCommand : DbCommandBase<TimesheetDaily>
    {
        private readonly Guid _id;
        private readonly TimesheetsDbContext _context;

        public DeleteTimesheetDailyCommand(Guid id, TimesheetsDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetDaily>> PerformCommandAsync()
        {
            var entityForDeletion = _context.TimesheetDailies.FirstOrDefaultAsync(timesheetDaily => timesheetDaily.Id == _id);
            entityForDeletion.Result.IsDeleted = true;
            var resultEntity = _context.TimesheetDailies.Update(entityForDeletion.Result);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resources.TimesheetDailyDeletionError);

            return DbResult<TimesheetDaily>.Success(resultEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
