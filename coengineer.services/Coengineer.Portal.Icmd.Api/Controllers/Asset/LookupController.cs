using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Icmd.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Coengineer.Portal.Icmd.Api.Controllers
{
    /// <summary>
    /// Icmd Lookup Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("electrical")]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService _icmdLookupService;

        public LookupController(
            ILookupService icmdLookupService
            )
        {
            _icmdLookupService = icmdLookupService;
        }

        /// <summary>
        /// Gets the list of Asset options
        /// </summary>
        [HttpGet]
        [Route("lookup/assets")]
        public async Task<IActionResult> GetAssetsAsync()
        {
            var response = await _icmdLookupService.GetAssetsAsync();
            return Ok(response);
        }
    }
}
