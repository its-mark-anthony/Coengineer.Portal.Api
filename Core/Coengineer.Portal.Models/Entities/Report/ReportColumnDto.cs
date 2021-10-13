using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportColumnDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public string DisplayName { get; set; }

        public DataType DataType { get; set; }

        public DataOperator? DataOperator { get; set; }
    }
}
