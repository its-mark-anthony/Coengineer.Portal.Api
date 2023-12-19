using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Attachments controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentService _attachmentService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="attachmentService">Attachments Service</param>
        public AttachmentController(IAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        /// <summary>
        /// Gets the attachment details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("attachments/{id}")]
        [AuthorizePermission(PermissionCode.AttachmentView)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> GetAttachmentAsync(Guid id)
        {
            var entity = await _attachmentService.GetAttachmentAsync(id);
            return Ok(entity);
        }

        /// <summary>
        /// Gets the attachments
        /// </summary>
        /// <param name="criteria">Search criteria</param>
        [HttpGet]
        [Route("attachments")]
        [AuthorizePermission(PermissionCode.AttachmentView)]
        [ProducesResponseType(typeof(Response<List<AttachmentDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAttachmentsAsync([FromQuery] AttachmentsCriteriaDto criteria)
        {
            var status = await _attachmentService.GetAttachmentsAsync(criteria);
            return Ok(status);
        }

        /// <summary>
        /// Upload the attachment and save to database the attachment information
        /// </summary>
        /// <param name="attachment">Entity payload attachment</param>
        [HttpPost]
        [Route("attachments")]
        [AuthorizePermission(PermissionCode.AttachmentManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UploadAttachmentAsync([FromBody] AttachmentUploadDto attachment)
        {
            var status = await _attachmentService.UploadAttachmentAsync(attachment);
            return Ok(status);
        }

        /// <summary>
        /// Upload the attachments and save to database the attachment information
        /// </summary>
        /// <param name="attachments">Entity payload attachments</param>
        [HttpPost]
        [Route("attachments/list")]
        [AuthorizePermission(PermissionCode.AttachmentView)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UploadAttachmentsAsync([FromBody] AttachmentUploadRequestsDto attachments)
        {
            var status = await _attachmentService.UploadAttachmentsAsync(attachments);
            return Ok(status);
        }

        /// <summary>
        /// Deletes the attachment by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("attachments/{id}")]
        [AuthorizePermission(PermissionCode.AttachmentManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var entity = await _attachmentService.DeleteAttachmentAsync(id);
            return Ok(entity);
        }
    }
}
