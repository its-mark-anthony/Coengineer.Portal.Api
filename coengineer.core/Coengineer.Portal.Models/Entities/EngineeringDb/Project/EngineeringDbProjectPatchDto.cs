using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EngineeringDbProjectPatchDto : IPatchable
    {
        public string Name { get; set; }

        public string Description { get; set; }
    }
}
