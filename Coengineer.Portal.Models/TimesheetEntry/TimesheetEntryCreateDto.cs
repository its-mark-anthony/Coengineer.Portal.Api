namespace Coengineer.Portal.Models
{
    public class TimesheetEntryCreateDto : EntityBaseDto
    {
        public int TimesheetDailyId { get; set; }
        public string TimeIn { get; set; }
        public string TimeOut { get; set; }
        public int ProjectId { get; set; }
        public string Comment { get; set; }
    }
}
