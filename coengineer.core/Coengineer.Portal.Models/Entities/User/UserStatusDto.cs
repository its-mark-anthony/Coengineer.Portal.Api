namespace Coengineer.Portal.Models
{
    public class UserStatusDto
    {
        public bool HasPendingTimesheetApprovals { get; set; }
        public bool HasPendingTimeoffApprovals { get; set; }
    }
}
