using System;
using System.Security.Claims;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public sealed class UserContext : IUserContext
    {
        public Guid UserId { get; set; }

        public Guid? CompanyId { get; set; }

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
            FirstName = GetClaimValue(claimsIdentity, ApiConstants.ClaimGivenName);
            LastName = GetClaimValue(claimsIdentity, ApiConstants.ClaimSurname);
            Email = GetClaimValue(claimsIdentity, ApiConstants.ClaimEmail);
            MobilePhone = GetClaimValue(claimsIdentity, ApiConstants.ClaimMobilePhone);
        }

        /// <summary>
        /// Updates the user id information
        /// </summary>
        /// <param name="userId">UserId of the user currently logged in</param>
        public void UpdateUserId(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// Updates the user company id information
        /// </summary>
        /// <param name="companyId">CompanyId of the user currently logged in</param>
        public void UpdateCompanyId(Guid companyId)
        {
            CompanyId = companyId;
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
