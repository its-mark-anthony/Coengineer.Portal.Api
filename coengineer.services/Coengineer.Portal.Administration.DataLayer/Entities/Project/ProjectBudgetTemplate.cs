using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectBudgetTemplate : DbEntityBase
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public int DisplayOrder { get; set; }

        public BudgetType Type { get; set; }

        public decimal Value { get; set; }

        public decimal Forecast { get; set; }

        public decimal CostRate { get; set; }

        public decimal SellRate { get; set; }

        public bool AllowTimeEntry { get; set; }

        public Guid? ParentId { get; set; }

        public CompanyCategoryType CategoryType { get; set; }

        public virtual ProjectBudgetTemplate ParentBudgetTemplate { get; set; }

        public virtual ICollection<ProjectBudgetTemplate> BudgetTemplates { get; set; }
    }
}
