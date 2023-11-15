using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Information controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class InformationsController : ControllerBase
    {
        private readonly IInformationService _informationService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="informationService">Information Service</param>
        public InformationsController(IInformationService informationService)
        {
            _informationService = informationService;
        }

        [HttpGet]
        [Route("informations/user-status")]
        [ProducesResponseType(typeof(Response<UserStatusDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetUserStatusAsync()
            => Ok(await _informationService.GetUserStatusAsync());
    }
}
