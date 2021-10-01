using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportColumnSaveDto
    {
        [PropertyRequired]
        public int DisplayOrder { get; set; }

        [PropertyRequired]
        public string FieldName { get; set; }

        [PropertyRequired]
        public string DisplayName { get; set; }

        [PropertyRequired]
        public DataType DataType { get; set; }

        public DataOperator? DataOperator { get; set; }
    }
}
