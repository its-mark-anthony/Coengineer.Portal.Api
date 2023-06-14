using System.Collections.Generic;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class Application : DbEntityIdBase
    {
        public string Name { get; set; }

        public string NormalizedName { get; set; }

        public string Code { get; set; }

        public ICollection<ApplicationEnvironment> Environments { get; set; }
    }
}
