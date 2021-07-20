using System;

namespace Coengineer.Portal.Models
{
    public class UserReportResponseDto : IReportResponseBaseDto
    {
        public Guid? Id { get; set; }

        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public bool? EmploymentStatus { get; set; }
    }
}
