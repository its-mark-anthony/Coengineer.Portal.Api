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
            NotifyOptionChanged();
        }

        /// <summary>
        /// Clears the user information
        /// </summary>
        private void ClearUserInformation()
        {
            UserId = Guid.Empty;
            CompanyId = Guid.Empty;
            HasUserInformation = false;
            NotifyOptionChanged();
        }

        /// <summary>
        /// Subscribes to options changes
        /// </summary>
        /// <param name="optionsChangedHandler">Options changed event handlers</param>
        public void SubscribeToOptionChanged(EventHandler optionsChangedHandler)
        {
            if (Equals(OptionsChanged, null)) {
                OptionsChanged += optionsChangedHandler;
                return;
            }

            // Because HttpClientOption is a singleton and its instance is running
            // for every microservices. We need to make sure that it has only 1 subscriber
            // for the active microservice, otherwise it will cause memory leak.
            OptionsChanged -= OptionsChanged.GetInvocationList()[0] as EventHandler;
            OptionsChanged += optionsChangedHandler;
        }

        /// <summary>
        /// Notifies the changes on the subscribers
        /// </summary>
        public void NotifyOptionChanged()
        {
            if (Equals(OptionsChanged, null)) return;

            // Return immediately when no data to be invoked
            if (string.IsNullOrWhiteSpace(JwtToken)
                && Equals(UserId, default(Guid))
                && Equals(CompanyId, default(Guid))) return;
            OptionsChanged.Invoke(this, null);
        }
    }
}
