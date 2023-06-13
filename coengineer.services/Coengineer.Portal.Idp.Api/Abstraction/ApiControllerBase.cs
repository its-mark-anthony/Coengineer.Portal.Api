using Coengineer.Portal.Idp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    public class ApiControllerBase : ControllerBase
    {
        protected readonly ILogger logger;

        public ApiControllerBase(ILogger<ApiControllerBase> logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Converts the API response to JSON Entity Equivalent
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        protected ObjectResult ApiResponse<TEntity>(Response<TEntity> response)
        {
            return response.Succeeded ?
                MapApiSuccessResponse(response) :
                MapApiErrorResponse(response);
        }

        /// <summary>
        /// Map the API Entity Successful Response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiSuccessResponse<TEntity>(Response<TEntity> response)
        {
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Map the API Error Response
        /// </summary>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiErrorResponse<TEntity>(Response<TEntity> response)
        {
            // TODO(apascual): Try to improve the error message return to API
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
