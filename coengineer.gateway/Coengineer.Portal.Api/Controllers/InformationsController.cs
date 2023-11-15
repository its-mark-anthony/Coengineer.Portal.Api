using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Information controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class InformationsController : ApiControllerBase
    {
        private readonly IApiInformationService _apiInformationService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiInformationService">API Information Service</param>
        public InformationsController(
            IMapper mapper,
            ILogger<InformationsController> logger,
            IApiInformationService apiInformationService)
            : base(logger, mapper)
        {
            _apiInformationService = apiInformationService;
        }

        /// <summary>
        /// Get the users status
        /// </summary>
        /// <returns>User status information</returns>
        [HttpGet]
        [Route("informations/user-status")]
        [ProducesResponseType(typeof(Response<UserStatusDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetUserStatusAsync()
            => ApiResponse(await _apiInformationService.GetUserStatusAsync());
    }
}
