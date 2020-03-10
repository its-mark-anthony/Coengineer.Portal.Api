using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class CreateTimesheetCommand : DbCommandBase<Timesheet>
    {
        private readonly Timesheet _payload;

        public CreateTimesheetCommand(TimesheetsDbContext context, Timesheet payload)
            : base(context)
        {
            _payload = payload;
        }

        protected override Timesheet PerformCommand()
        {
            // TODO(apascual): Create the record without saving, the execute process will save it automatically
            throw new NotImplementedException();
        }

        protected override bool ValidatePayload()
        {
            // TODO(apascual): Do the validation of payload before hand
            throw new NotImplementedException();
        }
    }
}
