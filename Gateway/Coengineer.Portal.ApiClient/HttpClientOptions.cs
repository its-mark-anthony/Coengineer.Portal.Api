using System;

namespace Coengineer.Portal.ApiClient
{
    public class HttpClientOptions : IHttpClientOptions
    {
        public string JwtToken { get; private set; }

        public Guid UserId { get; private set; }

        public Guid CompanyId { get; private set; }

        public bool HasUserInformation { get; private set; }

        public event EventHandler OptionsChanged;

        /// <summary>
        /// Sets the JWT Token
        /// </summary>
        /// <param name="jwtToken">JWT Token to be set</param>
        public void SetJwtToken(string jwtToken)
        {
            if (Equals(JwtToken, jwtToken) || string.IsNullOrWhiteSpace(jwtToken)) return;

            JwtToken = jwtToken;
            ClearUserInformation();
        }

        /// <summary>
        /// Sets the User information including company profile
        /// </summary>
        /// <param name="userId">UserId of the user currently loggedIn</param>
        /// <param name="companyId">CompanyId of the user currently loggedIn</param>
        public void SetUserInformation(Guid userId, Guid companyId)
        {
            if (UserId == userId || Equals(userId, default(Guid))) return;

            UserId = userId;
            CompanyId = companyId;
            HasUserInformation = !Equals(UserId, null) && !Equals(UserId, Guid.Empty);
        }

        /// <summary>
        /// Clears the user information
        /// </summary>
        private void ClearUserInformation()
        {
            UserId = Guid.Empty;
            CompanyId = Guid.Empty;
            HasUserInformation = false;
        }
    }
}
