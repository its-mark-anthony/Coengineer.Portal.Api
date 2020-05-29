using System;
using System.Security.Claims;

namespace Coengineer.Portal.Core
{
    public interface IUserContext
    {
        Guid AuthorizeUserId { get; }

        Guid AuthorizeCompanyId { get; }

        string FirstName { get; }

        string LastName { get; }

        string Email { get; }

        string MobilePhone { get; }

        string TimeZone { get; }

        string FullName { get; }

        void UpdateUserByIdentity(ClaimsIdentity claimsIdentity);
    }
}
