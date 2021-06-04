using System.Collections.Generic;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected readonly IMapper mapper;
        protected readonly ILogger logger;
        protected readonly IUserContext userContext;

        public ApiControllerBase(
            ILogger<ApiControllerBase> logger,
            IMapper mapper = null)
        {
            this.logger = logger;
            this.mapper = mapper;
            userContext = UserContext.GetInstance();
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
        /// Converts the API response to JSON Collection Equivalent
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        protected ObjectResult ApiResponse<TEntity>(Response<List<TEntity>> response)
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
        /// Map the API Collection Entity Successful Response
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be mapped</typeparam>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiSuccessResponse<TEntity>(Response<List<TEntity>> response)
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

        /// <summary>
        /// Map the API List Error Response
        /// </summary>
        /// <param name="response">Response to be converted</param>
        private ObjectResult MapApiErrorResponse<TEntity>(Response<List<TEntity>> response)
        {
            // TODO(apascual): Try to improve the error message return to API
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
