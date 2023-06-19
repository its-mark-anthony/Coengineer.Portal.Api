using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorCode
    {
        ErrorCode,
        ServerException,
        InvalidPayload,
        BadRequest,
        Unauthorized,
        Forbidden,
        NotFound,
        UnprocessableEntity,
        Locked,
        InternalServerError,
        GatewayTimeout,

        DatabaseError,

        FieldError,
        AlreadyExisting,
        NotExisting,
        HasDuplicateItemsInList,
        HasEmptyList,
        InvalidRequest,

        ValidationError,
    }
}
