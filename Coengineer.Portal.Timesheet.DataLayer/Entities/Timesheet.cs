using Coengineer.Portal.Core;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class Timesheet : DbEntityBase
    {
        public int Status { get; set; }
        public int ApprovedBy { get; set; }
    }
}
