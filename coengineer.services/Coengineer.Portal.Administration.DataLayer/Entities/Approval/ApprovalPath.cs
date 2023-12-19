using Coengineer.Portal.Core;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalPath : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public virtual ICollection<ApprovalPathItem> ApprovalPathItems { get; set; }
    }
}
