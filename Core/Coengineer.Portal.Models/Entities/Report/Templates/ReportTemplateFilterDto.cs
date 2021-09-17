using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateFilterDto
    {
        public string FieldName { get; set; }

        public string DisplayName { get; set; }

        public DataType DataType { get; set; }

        public ReportTemplateFilterDto(string fieldName, string displayName, DataType dataType)
        {
            FieldName = fieldName;
            DisplayName = displayName;
            DataType = dataType;
        }
    }
}
