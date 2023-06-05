using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class ProjectUserBillingDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public decimal BillableHours { get; set; }

        public decimal NonBillableHours { get; set; }

        public decimal Utilisation => NonBillableHours != 0 && BillableHours != 0 ?
            NonBillableHours / BillableHours * 100 : 0M;

        public IEnumerable<TimesheetEntryDto> TimesheetEntries { get; set; }
    }
}
