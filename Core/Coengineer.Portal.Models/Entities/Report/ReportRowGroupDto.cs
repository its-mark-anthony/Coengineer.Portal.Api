namespace Coengineer.Portal.Models
{
    public class ReportRowGroupDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public ReportColumnDto ReportColumn { get; set; }
    }
}
