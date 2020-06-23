using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportTemplateColumn : DbEntityBase
    {
        public Guid ReportTemplateId { get; set; }

        public Guid ColumnId { get; set; }

        public int Operator { get; set; }

        public virtual Column Column { get; set; }
    }
}
