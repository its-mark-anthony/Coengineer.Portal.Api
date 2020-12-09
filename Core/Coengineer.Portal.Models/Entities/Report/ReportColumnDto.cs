using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportColumnDto : EntityBaseDto
    {
        public Guid ColumnId { get; set; }

        public string FieldName { get; set; }

        public DataOperator Operator { get; set; }

        public ColumnDto Column { get; set; }

        public int DisplayOrder { get; set; }
    }
}
