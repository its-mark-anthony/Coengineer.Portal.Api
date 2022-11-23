using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class Project : DbEntityBase, IDeletable
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsDeleted { get; set; }

        public virtual ICollection<Device> Devices { get; set; }

        public virtual ICollection<Cable> Cables { get; set; }
    }
}