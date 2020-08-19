namespace Coengineer.Portal.Models
{
    public class UserRoleDto : EntityBaseDto
    {
        public UserDto User { get; set; }

        public RoleDto Role { get; set; }
    }
}
