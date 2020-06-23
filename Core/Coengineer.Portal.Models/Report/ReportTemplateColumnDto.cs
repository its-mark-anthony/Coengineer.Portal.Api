using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateColumnDto : EntityBaseDto
    {
        public Guid ReportTemplateId { get; set; }

        public Guid ColumnId { get; set; }

        public DataOperator Operator { get; set; }

        public ColumnDto Column { get; set; }
    }
}
