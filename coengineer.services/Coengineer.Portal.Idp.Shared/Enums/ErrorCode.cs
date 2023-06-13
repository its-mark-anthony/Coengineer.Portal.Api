using System.Text.Json.Serialization;

namespace Coengineer.Portal.Idp.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorCode
    {
        None,
        BadRequest,

        UserNotFound,
        EmailNotConfirmed,
        InvalidUserAccount,
        InvalidPasswordFormat,
        InvalidConfirmEmailToken,
        InvalidTokenProvided,
        RoleNotFound
    }
}
