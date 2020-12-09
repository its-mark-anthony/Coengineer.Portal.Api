using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportColumn : DbEntityBase
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public Guid ReportColumnGroupId { get; set; }

        public Guid ColumnId { get; set; }

        public DataOperator Operator { get; set; }

        public virtual Column Column { get; set; }
    }
}
