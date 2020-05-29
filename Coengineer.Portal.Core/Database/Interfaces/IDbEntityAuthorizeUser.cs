using System;

namespace Coengineer.Portal.Core
{
    public interface IDbEntityAuthorizeUser
    {
        public Guid AuthorizeUserId { get; set; }
    }
}
