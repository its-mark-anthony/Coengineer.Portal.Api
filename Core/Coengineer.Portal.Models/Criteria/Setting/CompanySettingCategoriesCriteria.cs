using System;

namespace Coengineer.Portal.Models
{
    public class CompanySettingCategoriesCriteria : EntityBaseCriteria
    {
        public Guid? CompanyId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
