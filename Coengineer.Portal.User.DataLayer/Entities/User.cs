using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.User.DataLayer
{
    public class User : DbEntityBase
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public Guid Company { get; set; }

        public Guid Department { get; set; }
    }
}
