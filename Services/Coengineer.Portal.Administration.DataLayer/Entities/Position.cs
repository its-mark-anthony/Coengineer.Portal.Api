using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Position : DbEntityBase
    {
        public string Name { get; set; }

        public PositionType Type { get; set; }

        public virtual ICollection<CompanyPosition> CompanyPositions { get; set; }
    }
}
