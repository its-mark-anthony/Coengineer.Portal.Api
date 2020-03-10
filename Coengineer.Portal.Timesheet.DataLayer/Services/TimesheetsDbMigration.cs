using Coengineer.Portal.Core;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetsDbMigration : DbMigrationBase, ITimesheetsDbMigration
    {
        public TimesheetsDbMigration(TimesheetsDbContext context)
            :base (context)
        {
        }
    }
}
