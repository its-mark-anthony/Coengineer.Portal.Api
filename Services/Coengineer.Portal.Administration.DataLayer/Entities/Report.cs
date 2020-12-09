using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Report : DbEntityBase, IDbEntityAuthorizeUser
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid UserId { get; set; }

        public Guid ModuleId { get; set; }

        public Guid ModuleTemplateId { get; set; }

        public virtual User User { get; set; }

        public virtual Module Module { get; set; }

        public virtual ModuleTemplate ModuleTemplate { get; set; }

        public virtual IEnumerable<ReportColumnGroup> ReportColumnGroups { get; set; }

        public virtual IEnumerable<ReportFilterColumnGroup> ReportFilterColumnGroups { get; set; }

        public virtual IEnumerable<ReportRowGroup> ReportRowGroups { get; set; }
    }
}
