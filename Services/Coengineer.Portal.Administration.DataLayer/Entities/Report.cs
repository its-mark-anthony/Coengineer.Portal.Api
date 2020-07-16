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

        public Guid ReportTemplateId { get; set; }

        public virtual User User { get; set; }

        public virtual Module Module { get; set; }

        public virtual ReportTemplate ReportTemplate { get; set; }

        public virtual IEnumerable<ReportColumn> ReportColumns { get; set; }
    }
}
