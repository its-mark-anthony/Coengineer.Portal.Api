using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class Project : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool Deleted { get; set; }

        public virtual ICollection<Device> Devices { get; set; }
    }
}