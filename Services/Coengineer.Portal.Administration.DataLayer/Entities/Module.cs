using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Module : DbEntityBase
    {
        public EntityType Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
    }
}
