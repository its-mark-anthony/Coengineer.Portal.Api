using System;
using System.Security.Claims;

namespace Coengineer.Portal.Core
{
    public interface IUserContext
    {
        Guid UserId { get; }

        Guid? CompanyId { get; }

        string FirstName { get; }

        string LastName { get; }

        string Email { get; }

        string MobilePhone { get; }

        string TimeZone { get; }

        string FullName { get; }

        void UpdateUserByIdentity(ClaimsIdentity claimsIdentity);

        void UpdateUserId(Guid userId);

        void UpdateCompanyId(Guid companyId);
    }
}
