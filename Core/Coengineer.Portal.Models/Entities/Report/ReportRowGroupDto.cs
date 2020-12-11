namespace Coengineer.Portal.Models
{
    public class ReportRowGroupDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string ColumnName { get; set; }

        public virtual ReportColumnDto ReportColumn { get; set; }
    }
}
