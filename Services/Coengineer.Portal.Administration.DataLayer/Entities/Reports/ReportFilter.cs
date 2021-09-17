using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportFilter : DbEntityBase
    {
        public int DisplayOrder { get; set; }

        public string FieldName { get; set; }

        public string DisplayName { get; set; }

        public DataType DataType { get; set; }

        public Guid ReportFilterGroupId { get; set; }

        public virtual ReportFilterGroup ReportFilterGroup { get; set; }
    }
}
