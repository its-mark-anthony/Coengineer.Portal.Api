using System;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Coengineer.Portal.Core.Authentication
{
    public class AuthorizePermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        private readonly PermissionCode[] _permissions;

        public AuthorizePermissionAttribute(params PermissionCode[] permissions)
        {
            _permissions = permissions;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.User.Identity.IsAuthenticated) { return; }

            // Validate by user id information.
            var userContextService = context.HttpContext.RequestServices
                .GetService(typeof(IUserContext)) as IUserContext;
            if (userContextService?.UserId == Guid.Empty)
            {
                context.Result = MapApiErrorResponse();
                return;
            }

            // Validate by user role permissions.
            var hasPermission = userContextService.HasPermission(_permissions);
            if (!hasPermission)
            {
                context.Result = MapApiErrorResponse();
            }
        }

        private ObjectResult MapApiErrorResponse()
        {
            var response = Response<Error>.ForbiddenError(
                new Error()
                {
                    Code = ErrorCode.Forbidden,
                    Message = "You are forbidden to access this resource."
                });

            return new ObjectResult(response) { StatusCode = (int)ResponseStatusCode.Forbidden };
        }
    }
}

