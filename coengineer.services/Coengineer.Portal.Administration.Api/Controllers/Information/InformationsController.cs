using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class InformationsController : ControllerBase
    {
        private readonly IInformationService _informationService;

        public InformationsController(IInformationService informationService)
        {
            _informationService = informationService;
        }

        [HttpGet]
        [Route("informations/user-status")]
        public async Task<IActionResult> GetUserStatusAsync()
            => Ok(await _informationService.GetUserStatusAsync());
    }
}
