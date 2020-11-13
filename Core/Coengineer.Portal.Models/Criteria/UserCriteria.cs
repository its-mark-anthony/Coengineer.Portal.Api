using System;

namespace Coengineer.Portal.Models
{
    [Obsolete("Use UsersCriteria instead for generic purpose")]
    public class UserCriteria
    {
        public Guid? Id { get; set; }

        public string Email { get; set; }
    }
}
