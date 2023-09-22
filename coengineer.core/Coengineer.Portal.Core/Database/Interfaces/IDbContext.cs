using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IDbContext
    {
        IUserContext UserContext { get; }
    }
}

