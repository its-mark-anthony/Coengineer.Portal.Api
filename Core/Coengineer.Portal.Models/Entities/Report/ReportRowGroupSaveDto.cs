using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportRowGroupSaveDto
    {
        [PropertyRequired]
        public int DisplayOrder { get; set; }

        [PropertyObject]
        public ReportColumnSaveDto ReportColumn { get; set; }
    }
}
