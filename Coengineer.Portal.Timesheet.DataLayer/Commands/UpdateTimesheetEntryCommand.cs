using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class UpdateTimesheetEntryCommand : DbCommandBase<TimesheetEntry>
    {
        private readonly Guid _id;
        private readonly IMapper _mapper;
        private readonly TimesheetEntry _payload;
        private readonly TimesheetsDbContext _context;

        public UpdateTimesheetEntryCommand(Guid id, IMapper mapper, TimesheetEntry payload, TimesheetsDbContext context)
        {
            _id = id;
            _mapper = mapper;
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetEntry>> PerformCommandAsync()
        {
            var timesheetEntryForUpdate = _context.TimesheetEntries.FirstOrDefault(timesheetEntry => timesheetEntry.Id == _payload.Id);
            timesheetEntryForUpdate = _mapper.Map<TimesheetEntry>(_payload);

            var updatedResult = _context.TimesheetEntries.Update(timesheetEntryForUpdate);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetEntry>.Error(Resources.TimesheetEntryUpdateError);

            return DbResult<TimesheetEntry>.Success(updatedResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
