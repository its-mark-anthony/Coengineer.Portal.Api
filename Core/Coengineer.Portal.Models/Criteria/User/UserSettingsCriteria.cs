using System;

namespace Coengineer.Portal.Models
{
    public class UserSettingsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public string Name { get; set; }

        public bool SortSettings { get; set; }
    }
}
