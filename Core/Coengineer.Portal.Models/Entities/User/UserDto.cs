namespace Coengineer.Portal.Models
{
    public class UserDto : EntityBaseDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string FullName => $"{ FirstName } { LastName }";
    }
}
