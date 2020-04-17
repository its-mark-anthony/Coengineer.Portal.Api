using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Models
{
    public class UserDto : EntityBaseDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
