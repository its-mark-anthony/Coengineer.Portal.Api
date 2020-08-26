using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class UserUpdateDto
    {
        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public ActivationStatus Status { get; set; }
    }
}
