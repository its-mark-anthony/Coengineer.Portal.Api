using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportRowGroup : DbEntityBase
    {
        public int DisplayOrder { get; set; }

        public Guid ReportId { get; set; }

        public Guid ReportColumnId { get; set; }

        public virtual ReportColumn ReportColumn { get; set; }
    }
}
