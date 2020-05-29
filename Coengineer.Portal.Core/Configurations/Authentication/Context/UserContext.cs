using System;
using System.Security.Claims;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public sealed class UserContext : IUserContext
    {
        public Guid AuthorizeUserId { get; set; }

        public Guid AuthorizeCompanyId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        private static IUserContext _userContextInstance;

        private UserContext() { }

        /// <summary>
        /// Gets the instance of the UserContext
        /// </summary>
        /// <returns>Returns UserContext instance</returns>
        public static IUserContext GetInstance()
        {
            if (Equals(_userContextInstance, null))
            {
                _userContextInstance = new UserContext();
            }
            return _userContextInstance;
        }

        /// <summary>
        /// Updates the user by indetity claims
        /// </summary>
        /// <param name="claimsIdentity">Claims Identity</param>
        public void UpdateUserByIdentity(ClaimsIdentity claimsIdentity)
        {
            AuthorizeUserId = new Guid(GetClaimValue(claimsIdentity, ApiConstants.ClaimUserId));
            FirstName = GetClaimValue(claimsIdentity, ApiConstants.ClaimGivenName);
            LastName = GetClaimValue(claimsIdentity, ApiConstants.ClaimSurname);
            Email = GetClaimValue(claimsIdentity, ApiConstants.ClaimEmail);
            MobilePhone = GetClaimValue(claimsIdentity, ApiConstants.ClaimMobilePhone);

            // TODO(apascual):
            // 1. Need to add the AuthorizeCompanyId here, but how?
            // 2. Set the companyid to cookie? or should we put it in eventbus env?
            AuthorizeCompanyId = Guid.Empty;
        }

        /// <summary>
        /// Gets the claim value from claim type
        /// </summary>
        /// <param name="claimIdentity">Claims identity instance</param>
        /// <param name="claimType">Type of the claim which will be obtained</param>
        /// <returns>Claim value</returns>
        private string GetClaimValue(ClaimsIdentity claimsIdentity, string claimType)
        {
            var successfullyObtained = claimsIdentity.TryGetClaimValue(claimType, out var claimValue);
            return successfullyObtained ? claimValue : string.Empty;
        }
    }
}
