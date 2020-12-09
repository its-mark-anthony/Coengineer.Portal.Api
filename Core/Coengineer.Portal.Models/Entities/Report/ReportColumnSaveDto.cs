using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportColumnSaveDto
    {
        public Guid Id { get; set; }

        public string FieldName { get; set; }

        public Guid ColumnId { get; set; }

        public int DisplayOrder { get; set; }

        public DataOperator Operator { get; set; }
    }
}
