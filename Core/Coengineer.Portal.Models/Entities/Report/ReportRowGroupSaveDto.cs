using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportRowGroupSaveDto
    {
        [PropertyRequired]
        public int DisplayOrder { get; set; }

        [PropertyRequired]
        public string ReportColumnFieldName { get; set; }
    }
}
