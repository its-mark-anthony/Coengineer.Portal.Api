using System;

namespace Coengineer.Portal.Models
{
    public class ReportFilterSaveDto
    {
        public Guid Id { get; set; }

        public string FieldName { get; set; }

        public Guid ColumnId { get; set; }

        public int DisplayOrder { get; set; }
    }
}
