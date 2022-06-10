using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Invoice controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class InvoicesController : ApiControllerBase
    {
        private readonly IApiInvoiceService _apiInvoiceService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiInvoiceService">API Invoices Service</param>
        public InvoicesController(
            IMapper mapper,
            ILogger<InvoicesController> logger,
            IApiInvoiceService apiInvoiceService)
                : base(logger, mapper)
        {
            _apiInvoiceService = apiInvoiceService;
        }

        /// <summary>
        /// Get the list of invoices
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("invoices")]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        [ProducesResponseType(typeof(Response<List<InvoiceSummaryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] InvoicesCriteriaDto criteria)
        {
            var response = await _apiInvoiceService.GetInvoicesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the invoice details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("invoices/{id}")]
        [AuthorizePermission(PermissionCode.InvoiceView)]
        [ProducesResponseType(typeof(Response<InvoiceDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiInvoiceService.GetInvoiceAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Invoice
        /// </summary>
        /// <param name="payload">Payload to create the entity.</param>
        [HttpPost]
        [Route("invoices")]
        [AuthorizePermission(PermissionCode.InvoiceManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateInvoiceAsync([FromBody] InvoiceCreateDto payload)
        {
            var response = await _apiInvoiceService.CreateInvoiceAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Invoice by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("invoices/{id}")]
        [AuthorizePermission(PermissionCode.InvoiceManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateInvoiceAsync(Guid id,
            [FromBody] InvoiceUpdateDto payload)
        {
            var response = await _apiInvoiceService.UpdateInvoiceAsync(id, payload);
            return ApiResponse(response);
        }
    }
}
