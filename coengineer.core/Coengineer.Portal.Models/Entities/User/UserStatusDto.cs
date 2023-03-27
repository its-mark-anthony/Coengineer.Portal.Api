namespace Coengineer.Portal.Models
{
    public class UserStatusDto
    {
        // Pending on your own 
        public bool HasOwnPendingTimesheetApprovals { get; set; }
        public bool HasOwnPendingTimeoffApprovals { get; set; }

        public int TimesheetRejected { get; set; }
        public int TimesheetOverdue { get; set; }

        // Pending under your queue
        public int TimesheetPendingApprovals { get; set; }
        public int TimeoffPendingApprovals { get; set; }
        public int ProjectProcurementPendingApprovals { get; set; }
        public int ProjectInvoicePendingApprovals { get; set; }
    }
}
