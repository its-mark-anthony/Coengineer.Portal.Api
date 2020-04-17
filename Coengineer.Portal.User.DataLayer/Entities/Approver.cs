using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.User.DataLayer
{
    public class Approver : DbEntityBase
    {
        public Guid UserId { get; set; }
    }
}
