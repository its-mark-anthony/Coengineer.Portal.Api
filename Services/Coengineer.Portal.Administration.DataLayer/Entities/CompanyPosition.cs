using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanyPosition : DbEntityBase
    {
        public Guid CompanyId { get; set; }

        public virtual Company Company { get; set; }

        public Guid PositionId { get; set; }

        public virtual Position Position { get; set; }
    }
}
