using Coengineer.Portal.Shared;
using NodaTime;
using System;

namespace Coengineer.Portal.Models
{
    public class UserDto : EntityBaseDto
    {
        public string EmployeeId { get; set; }

        public EmploymentType EmploymentType { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public bool IsActive { get; set; }

        public string CompanyName { get; set; }

        public string PositionName { get; set; }

        public Instant? LastLoginOn { get; set; }

        public Guid? CompanyId { get; set; }

        public string FullName => $"{ FirstName } { LastName }";
    }
}
