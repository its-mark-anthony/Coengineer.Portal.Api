using System;

namespace Coengineer.Portal.Models
{
    public class UserSettingCategoriesCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
