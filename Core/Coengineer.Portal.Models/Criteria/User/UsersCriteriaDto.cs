using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UsersCriteriaDto : EntityBaseCriteria
    {
        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string MobilePhone { get; set; }

        public IEnumerable<bool> IsActive { get; set; }

        public IEnumerable<string> Emails { get; set; }
    }
}
