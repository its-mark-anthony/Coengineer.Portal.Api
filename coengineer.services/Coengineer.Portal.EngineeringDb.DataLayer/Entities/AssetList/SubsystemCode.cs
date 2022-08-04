using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class SubsystemCode : DbEntityBase
    {
        public string Code { get; set; }

        public Guid? SystemId { get; set; }

        public virtual SystemCode SystemCode { get; set; }

    }
}
