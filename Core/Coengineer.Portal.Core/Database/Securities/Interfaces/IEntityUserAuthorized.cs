using System;

namespace Coengineer.Portal.Core
{
    public interface IEntityUserAuthorized
    {
        public Guid UserId { get; set; }
    }
}
