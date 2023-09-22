using System.Collections.Generic;
using Coengineer.Portal.Idp.Models.Enums;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class Application : DbEntityIdBase
    {
        public string Name { get; set; }

        public string NormalizedName { get; set; }

        public ApplicationBit Code { get; set; }

        public ICollection<ApplicationEnvironment> Environments { get; set; }
    }
}
