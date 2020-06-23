using System;

namespace Coengineer.Portal.Models
{
    public class ReportColumnSaveDto
    {
        public Guid Id { get; set; }

        public Guid ColumnId { get; set; }

        public int Operator { get; set; }
    }
}
