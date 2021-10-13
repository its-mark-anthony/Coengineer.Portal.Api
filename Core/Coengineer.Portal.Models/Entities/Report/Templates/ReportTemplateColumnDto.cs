using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateColumnDto
    {
        public string FieldName { get; set; }

        public string DisplayName { get; set; }

        public DataType DataType { get; set; }

        public List<OptionItemDto> SummaryOptions { get; set; }

        public ReportTemplateColumnDto(
            string fieldName, string displayName, 
            DataType dataType, List<OptionItemDto> summaryOptions = null)
        {
            FieldName = fieldName;
            DisplayName = displayName;
            DataType = dataType;
            SummaryOptions = summaryOptions;
        }
    }
}
