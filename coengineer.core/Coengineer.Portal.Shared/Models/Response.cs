using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Coengineer.Portal.Shared
{
    public class Response<TData>
    {
        public HttpStatusCode StatusCode { get; set; }
        public TData Data { get; set; }
        public int TotalCount { get; set; }
        public List<Error> Errors { get; set; }

        public bool Succeeded => StatusCode == HttpStatusCode.OK;
        public bool Failed => !Succeeded;

        public static Response<TData> Success(TData result, int? totalCount = null)
        {
            var dataType = typeof(TData);
            var listFound = dataType.GetInterfaces()?
                .ToList()
                .Find(interfaceType => interfaceType.Name.Equals(typeof(IEnumerable<>).Name));

            var recordCount = dataType.IsArray || listFound != null ?
                (result as IEnumerable<object>).Count() :
                result == null ? 0 : 1;

            return new Response<TData>()
            {
                StatusCode = HttpStatusCode.OK,
                Data = result,
                TotalCount = totalCount ?? recordCount,
                Errors = null
            };
        }

        public static Response<TData> InternalServerError(params Error[] errors)
        {
            return Error(HttpStatusCode.InternalServerError, errors);
        }

        public static Response<TData> BadRequestError(params Error[] errors)
        {
            return Error(HttpStatusCode.BadRequest, errors);
        }

        public static Response<TData> BadRequestError(params string[] messages)
        {
            var errors = new List<Error>();
            Array.ForEach(messages, message =>
            {
                errors.Add(new Error()
                {
                    Code = ErrorCode.BadRequest,
                    Message = message
                });
            });
            return Error(HttpStatusCode.BadRequest, errors.ToArray());
        }

        public static Response<TData> DatabaseRequestError(params string[] messages)
        {
            var errors = new List<Error>();
            Array.ForEach(messages, message =>
            {
                errors.Add(new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = message
                });
            });
            return Error(HttpStatusCode.BadRequest, errors.ToArray());
        }

        public static Response<TData> NotFoundError(params string[] messages)
        {
            var errors = new List<Error>();
            Array.ForEach(messages, message =>
            {
                errors.Add(new Error()
                {
                    Code = ErrorCode.NotFound,
                    Message = message
                });
            });
            return Error(HttpStatusCode.BadRequest, errors.ToArray());
        }

        public static Response<TData> GatewayTimeoutError(params Error[] errors)
        {
            return Error(HttpStatusCode.GatewayTimeout, errors);
        }

        public static Response<TData> UnprocessableEntityError(params Error[] errors)
        {
            return Error(HttpStatusCode.UnprocessableEntity, errors);
        }

        public static Response<TData> UnprocessableEntityError(params string[] messages)
        {
            var errors = new List<Error>();
            Array.ForEach(messages, message =>
            {
                errors.Add(new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = message
                });
            });
            return Error(HttpStatusCode.UnprocessableEntity, errors.ToArray());
        }

        public static Response<TData> ForbiddenError(params Error[] errors)
        {
            return Error(HttpStatusCode.Forbidden, errors);
        }

        public static Response<TData> ForbiddenRequestError(params string[] messages)
        {
            var errors = new List<Error>();
            Array.ForEach(messages, message =>
            {
                errors.Add(new Error()
                {
                    Code = ErrorCode.Forbidden,
                    Message = message
                });
            });
            return Error(HttpStatusCode.Forbidden, errors.ToArray());
        }

        public static Response<TData> Error(HttpStatusCode code, params Error[] errors)
        {
            return new Response<TData>()
            {
                StatusCode = code,
                Data = default,
                TotalCount = 0,
                Errors = errors?.ToList()
            };
        }
    }
}
