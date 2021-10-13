using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateColumnGroupDto
    {
        public string Name { get; set; }

        public ICollection<ReportTemplateColumnDto> ReportTemplateColumns { get; set; }

        public ReportTemplateColumnGroupDto(
            string name,
            ICollection<ReportTemplateColumnDto> reportTemplateColumns)
        {
            Name = name;
            ReportTemplateColumns = reportTemplateColumns;
        }
    }
}
