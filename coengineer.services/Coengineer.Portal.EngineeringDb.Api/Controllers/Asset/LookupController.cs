using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Coengineer.Portal.EngineeringDb.Api.Controllers
{
    /// <summary>
    /// Engineering DB Lookup Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("engineeringdb")]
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
