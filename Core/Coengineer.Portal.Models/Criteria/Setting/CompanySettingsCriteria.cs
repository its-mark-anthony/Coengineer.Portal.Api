using System;

namespace Coengineer.Portal.Models
{
    public class CompanySettingsCriteria : EntityBaseCriteria
    {
        public Guid? CompanyId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
