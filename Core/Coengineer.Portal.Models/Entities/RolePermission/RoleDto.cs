namespace Coengineer.Portal.Models
{
    public class RoleDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsSystemAdmin { get; set; }
    }
}
