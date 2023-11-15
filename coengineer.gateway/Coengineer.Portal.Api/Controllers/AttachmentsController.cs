using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Attachments controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class AttachmentsController : ApiControllerBase
    {
        private readonly IApiAttachmentService _apiAttachmentService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiAttachmentService">API Attachments Service</param>
        public AttachmentsController(
            IMapper mapper,
            ILogger<AttachmentsController> logger,
            IApiAttachmentService apiAttachmentService)
            : base(logger, mapper)
        {
            _apiAttachmentService = apiAttachmentService;
        }

        /// <summary>
        /// Gets the attachment details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("attachments/{id}")]
        [AuthorizePermission(PermissionCode.AttachmentView)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAttachmentAsync(Guid id)
        {
            var response = await _apiAttachmentService.GetAttachmentAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Upload the attachment and save to database the attachment information
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("attachments")]
        [AuthorizePermission(PermissionCode.AttachmentManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UploadAttachmentAsync(
            [FromBody] AttachmentUploadDto payload)
        {
            var response = await _apiAttachmentService.UploadAttachmentAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the attachment by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("attachments/{id}")]
        [AuthorizePermission(PermissionCode.AttachmentManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAttachmentAsync(Guid id)
        {
            var response = await _apiAttachmentService.DeleteAttachmentAsync(id);
            return ApiResponse(response);
        }
    }
}
