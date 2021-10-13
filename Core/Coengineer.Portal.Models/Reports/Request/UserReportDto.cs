using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UserReportDto : IReportBaseDto
    {
        public Guid? Id { get; set; }

        public string EmployeeId { get; set; }

        public bool? EmploymentStatuses { get; set; }

        public IEnumerable<string> Emails { get; set; }
    }
}
