namespace Coengineer.Portal.Models
{
    public class RolePermissionDto : EntityBaseDto
    {
        public RoleDto Role { get; set; }

        public PermissionDto Permission { get; set; }
    }
}
