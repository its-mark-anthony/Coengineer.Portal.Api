namespace Coengineer.Portal.Models
{
    public class RoleCreateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsSystemAdmin { get; set; }
    }
}
