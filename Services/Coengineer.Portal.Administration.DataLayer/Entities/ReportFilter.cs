using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportFilter : DbEntityBase
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public Guid ReportFilterGroupId { get; set; }

        public Guid ColumnId { get; set; }

        public virtual Column Column { get; set; }
    }
}
