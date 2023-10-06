using System.Collections.Generic;
using System;

namespace Coengineer.Portal.Models
{
    public class ProjectUtilisationDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public decimal BillableHours { get; set; }

        public decimal NonBillableHours { get; set; }

        public decimal BillableHoursPercentage { get; set; }

        public decimal NonBillableHoursPercentage { get; set; }
    }
}
