using System;

namespace Coengineer.Portal.Models
{
    public class CompanySettingsCriteria : EntityBaseCriteria
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public bool SortSettings { get; set; }
    }
}
