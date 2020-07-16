using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateColumnSaveDto
    {
        public Guid Id { get; set; }

        public Guid ReportTemplateId { get; set; }

        public Guid ColumnId { get; set; }

        public DataOperator Operator { get; set; }
    }
}
