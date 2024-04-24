using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateColumnDto(
        string fieldName,
        string displayName,
        DataType dataType,
        List<OptionItemDto> summaryOptions = null)
    {
        public string FieldName { get; set; } = fieldName;

        public string DisplayName { get; set; } = displayName;

        public DataType DataType { get; set; } = dataType;

        public List<OptionItemDto> SummaryOptions { get; set; } = summaryOptions;
    }
}
