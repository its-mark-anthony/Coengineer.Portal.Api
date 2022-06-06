using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UsersCriteriaDto : BaseFilterCriteria
    {
        public string UserName { get; set; }

        public string Email { get; set; }

        public string CompanyName { get; set; }

        public string PositionName { get; set; }

        public IEnumerable<bool> IsActive { get; set; }

        public IEnumerable<string> Emails { get; set; }
    }
}
