using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Coengineer.Portal.Api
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

            var userContext = UserContext.GetInstance();
            var hasPermission = userContext.HasPermission(_permissions);

            if (!hasPermission)
            {
                context.Result = MapApiErrorResponse();
            }
        }

        private ObjectResult MapApiErrorResponse()
        {
            var apiResponse = new ServiceResponseBase()
            {
                StatusCode = ResponseStatusCode.Forbidden,
                Errors = new List<ErrorBase>()
                {
                    new ErrorBase()
                    {
                        Code = ErrorCode.Forbidden,
                        Message = Resource.GetString(CoreResource.RequestForbidden)
                    }
                }
            };
            return new ObjectResult(apiResponse) { StatusCode = (int)apiResponse.StatusCode };
        }
    }
}
