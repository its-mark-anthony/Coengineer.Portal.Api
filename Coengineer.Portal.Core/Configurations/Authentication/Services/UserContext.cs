namespace Coengineer.Portal.Core
{
    public class UserContext : IUserContext
    {
        public string UserAssignedId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }
    }
}
