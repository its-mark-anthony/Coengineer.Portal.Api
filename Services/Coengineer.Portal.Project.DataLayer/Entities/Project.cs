using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Project.DataLayer
{
    public class Project : DbEntityBase, IDbEntityAuthorizeCompany
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public BillingType BillingType { get; set; }

        public BillingRate BillingRate { get; set; }

        public TimeExpense TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Billing { get; set; }

        public int DisplayOrder { get; set; }

        public virtual IEnumerable<Task> Tasks { get; set; }
    }
}
