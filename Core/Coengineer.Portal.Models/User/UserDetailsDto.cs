using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Models
{
    public class UserDetailsDto : UserDto
    {
        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
