using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UserIdentityDto
    {
        public Guid UserId { get; set; }

        public Guid CompanyId { get; set; }

        public string DepartmentId { get; set; }
    
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public IEnumerable<PermissionDto> Permissions { get; set; }
    }
}
