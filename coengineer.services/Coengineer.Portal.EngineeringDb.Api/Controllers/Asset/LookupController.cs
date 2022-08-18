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

        /// <summary>
        /// Gets the list of Model options
        /// </summary>
        [HttpGet]
        [Route("lookup/models")]
        public async Task<IActionResult> GetDeviceModelsAsync()
        {
            var response = await _lookupService.GetDeviceModelsAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Tag options
        /// </summary>
        [HttpGet]
        [Route("lookup/tags")]
        public async Task<IActionResult> GetTagsAsync()
        {
            var response = await _lookupService.GetTagsAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Device Type options
        /// </summary>
        [HttpGet]
        [Route("lookup/types")]
        public async Task<IActionResult> GetDeviceTypesAsync()
        {
            var response = await _lookupService.GetDeviceTypesAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Junction Box Number options
        /// </summary>
        [HttpGet]
        [Route("lookup/junctions")]
        public async Task<IActionResult> GetJunctionBoxNumbersAsync()
        {
            var response = await _lookupService.GetJunctionBoxNumbersAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Manufacturers options
        /// </summary>
        [HttpGet]
        [Route("lookup/manufacturers")]
        public async Task<IActionResult> GetManufacturersAsync()
        {
            var response = await _lookupService.GetManufacturersAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Reference Documents options
        /// </summary>
        [HttpGet]
        [Route("lookup/documents")]
        public async Task<IActionResult> GetReferenceDocumentsAsync([FromQuery] ReferenceDocumentCriteriaDto criteria)
        {
            var response = await _lookupService.GetReferenceDocumentsAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Reference Document Type options
        /// </summary>
        [HttpGet]
        [Route("lookup/document-types")]
        public async Task<IActionResult> GetReferenceDocumentTypesAsync()
        {
            var response = await _lookupService.GetReferenceDocumentTypesAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Service Zone options
        /// </summary>
        [HttpGet]
        [Route("lookup/zones")]
        public async Task<IActionResult> GetServiceZonesAsync()
        {
            var response = await _lookupService.GetServiceZonesAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Skid Number options
        /// </summary>
        [HttpGet]
        [Route("lookup/skids")]
        public async Task<IActionResult> GetSkidNumbersAsync()
        {
            var response = await _lookupService.GetSkidNumbersAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Stand Number options
        /// </summary>
        [HttpGet]
        [Route("lookup/stands")]
        public async Task<IActionResult> GetStandNumbersAsync()
        {
            var response = await _lookupService.GetStandNumbersAsync();
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Subsystem Code options
        /// </summary>
        [HttpGet]
        [Route("lookup/subsystems")]
        public async Task<IActionResult> GetSubsystemCodesAsync([FromQuery] SubsystemCriteriaDto criteria)
        {
            var response = await _lookupService.GetSubsystemCodesAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of System Code options
        /// </summary>
        [HttpGet]
        [Route("lookup/systems")]
        public async Task<IActionResult> GetSystemCodesAsync()
        {
            var response = await _lookupService.GetSystemCodesAsync();
            return Ok(response);
        }
    }
}
