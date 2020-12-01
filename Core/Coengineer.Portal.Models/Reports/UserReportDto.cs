using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class UserReportDto : IReportBaseDto
    {
        public Guid? Id { get; set; }

        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public IEnumerable<string> Emails { get; set; }

        public string MobilePhone { get; set; }

        public IEnumerable<ActivationStatus> EmploymentStatuses { get; set; }
    }
}
