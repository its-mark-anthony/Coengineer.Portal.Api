using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalPath : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public virtual IEnumerable<ApprovalPathItem> ApprovalPathItems { get; set; }
    }
}
