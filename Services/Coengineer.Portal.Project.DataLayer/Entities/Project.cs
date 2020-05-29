using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Project.DataLayer
{
    public class Project : DbEntityBase, IDbEntityAuthorizeCompany
    {
        public Guid AuthorizeCompanyId { get; set; }

        public string Name { get; set; }

        public LocalDateTime StartDate { get; set; }

        public LocalDateTime EndDate { get; set; }

        public int Status { get; set; }

        public Guid CompanyId { get; set; }

        public int BillingType { get; set; }

        public int BillingRate { get; set; }

        public int TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }

        public Guid ProjectManagerId { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Billing { get; set; }

        public virtual IEnumerable<Task> Tasks { get; set; }
    }
}
