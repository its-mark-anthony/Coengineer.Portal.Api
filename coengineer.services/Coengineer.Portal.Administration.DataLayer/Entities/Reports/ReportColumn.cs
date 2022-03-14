using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportColumn : DbEntityBase
    {
        public int DisplayOrder { get; set; }

        public Guid ReportId { get; set; }

        public string FieldName { get; set; }

        public string DisplayName { get; set; }

        public DataType DataType { get; set; }

        public DataOperator DataOperator { get; set; }
    }
}
