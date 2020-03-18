using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class UpdateTimesheetDailyCommand : DbCommandBase<TimesheetDaily>
    {
        private readonly Guid _id;
        private readonly IMapper _mapper;
        private readonly TimesheetDaily _payload;
        private readonly TimesheetsDbContext _context;

        public UpdateTimesheetDailyCommand(Guid id, IMapper mapper, TimesheetDaily payload, TimesheetsDbContext context)
        {
            _id = id;
            _mapper = mapper;
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<TimesheetDaily>> PerformCommandAsync()
        {
            var timesheetDailyForUpdate = _context.TimesheetDailies.FirstOrDefault(timesheetDaily => timesheetDaily.Id == _payload.Id);
            timesheetDailyForUpdate = _mapper.Map<TimesheetDaily>(_payload);

            var updatedResult = _context.TimesheetDailies.Update(timesheetDailyForUpdate);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<TimesheetDaily>.Error(Resources.TimesheetDailyUpdateError);

            return DbResult<TimesheetDaily>.Success(updatedResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
