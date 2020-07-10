namespace Coengineer.Portal.Models
{
    public class TimesheetStatisticsDto
    {
        public int Approvals { get; set; }

        public int Rejections { get; set; }

        public int Pendings { get; set; }

        public int PendingOthers { get; set; }
    }
}
