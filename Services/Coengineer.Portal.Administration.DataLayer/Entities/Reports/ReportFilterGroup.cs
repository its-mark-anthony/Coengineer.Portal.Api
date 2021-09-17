using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportFilterGroup : DbEntityBase
    {
        public Guid ReportId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public GroupType GroupType { get; set; }

        public virtual ICollection<ReportFilter> ReportFilters { get; set; }
    }
}
