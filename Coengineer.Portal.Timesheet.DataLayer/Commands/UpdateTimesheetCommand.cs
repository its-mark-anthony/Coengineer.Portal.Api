using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class UpdateTimesheetCommand : DbCommandBase<Timesheet>
    {
        private readonly Guid _id;
        private readonly IMapper _mapper;
        private readonly Timesheet _payload;
        private readonly TimesheetsDbContext _context;

        public UpdateTimesheetCommand(Guid id, TimesheetsDbContext context, Timesheet payload, IMapper mapper)
        {
            _id = id;
            _mapper = mapper;
            _context = context;
            _payload = payload;
        }

        protected override async Task<DbResult<Timesheet>> PerformCommandAsync()
        {
            var timesheetForUpdate = _context.Timesheets.FirstOrDefault(timesheet => timesheet.Id == _id);
            timesheetForUpdate = _mapper.Map<Timesheet>(_payload);

            var updatedResult = _context.Timesheets.Update(timesheetForUpdate);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Timesheet>.Error(Resources.TimesheetUpdateError);

            return DbResult<Timesheet>.Success(updatedResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
