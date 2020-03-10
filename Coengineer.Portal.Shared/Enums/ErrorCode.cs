namespace Coengineer.Portal.Shared
{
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
        HasEmptyList
    }
}
