using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Electrical.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Coengineer.Portal.Electrical.Api.Controllers
{
    /// <summary>
    /// Electrical Lookup Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("electrical")]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService _lookupService;

        public LookupController(
            ILookupService lookupService
            )
        {
            _lookupService = lookupService;
        }

        /// <summary>
        /// Gets the list of Asset options
        /// </summary>
        [HttpGet]
        [Route("lookup/assets")]
        public async Task<IActionResult> GetAssetsAsync()
        {
            var response = await _lookupService.GetAssetsAsync();
            return Ok(response);
        }
    }
}
