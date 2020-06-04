using System;

namespace Coengineer.Portal.ApiClient
{
    public interface IHttpClientOptions
    {
        string JwtToken { get; }

        Guid UserId { get; }

        Guid CompanyId { get; }

        bool HasUserInformation { get;  }

        void SetJwtToken(string jwtToken);

        void SetUserInformation(Guid userId, Guid companyId);

        void SubscribeToOptionChanged(EventHandler optionsChangedHandler);

        void NotifyOptionChanged();
    }
}
