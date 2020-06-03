using Coengineer.Portal.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected readonly ILogger logger;
        protected readonly IUserContext userContext;

        public ApiControllerBase(ILogger<ApiControllerBase> logger)
        {
            this.logger = logger;
            userContext = UserContext.GetInstance();
        }

        /// <summary>
        /// Converts the API response to JSON Entity Equivalent
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        protected ObjectResult ApiResponse<TEntity>(ServiceEntityResponse<TEntity> response)
        {
            return response.IsSuccessful ?
                MapApiSuccessResponse(response) :
                MapApiErrorResponse(response);
        }

        /// <summary>
        /// Converts the API response to JSON Collection Equivalent
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        protected ObjectResult ApiResponse<TEntity>(ServiceCollectionResponse<TEntity> response)
        {
            return response.IsSuccessful ?
                MapApiSuccessResponse(response) :
                MapApiErrorResponse(response);
        }

        /// <summary>
        /// Map the API Entity Successful Response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiSuccessResponse<TEntity>(ServiceEntityResponse<TEntity> response)
        {
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Map the API Collection Entity Successful Response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiSuccessResponse<TEntity>(ServiceCollectionResponse<TEntity> response)
        {
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Map the API Error Response
        /// </summary>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiErrorResponse(ServiceResponseBase response)
        {
            // TODO(apascual): Try to improve the error message return to API
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
