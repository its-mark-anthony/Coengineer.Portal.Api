using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Report : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public EntityType EntityType { get; set; }

        public virtual ICollection<ReportFilterGroup> ReportFilterGroups { get; set; }

        public virtual ICollection<ReportColumn> ReportColumns { get; set; }

        public virtual ICollection<ReportRowGroup> ReportRowGroups { get; set; }
    }
}
