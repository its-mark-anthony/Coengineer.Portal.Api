using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportRowGroup : DbEntityBase
    {
        public Guid ReportId { get; set; }

        public Guid ReportColumnId { get; set; }

        public int DisplayOrder { get; set; }

        public virtual ReportColumn ReportColumn { get; set; }
    }
}
