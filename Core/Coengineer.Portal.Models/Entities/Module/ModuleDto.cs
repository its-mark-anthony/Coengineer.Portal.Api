using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ModuleDto : EntityBaseDto
    {
        public EntityType Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
    }
}
