using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class UserDto : EntityBaseDto
    {
        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string FullName => $"{ FirstName } { LastName }";

        public string TimeZone { get; set; }

        public string CompanyName { get; set; }

        public string PositionName { get; set; }

        public ActivationStatus Status { get; set; }

        public Instant? LastLoginOn { get; set; }
    }
}
