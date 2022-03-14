using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class PermissionDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public PermissionCode Code { get; set; }
    }
}
