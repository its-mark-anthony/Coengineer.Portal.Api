using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Idp.Models
{
    public class AuthUserDto
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public IList<string> Roles { get; set; }
    }
}
