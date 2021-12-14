using System;
﻿using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route(ApiConstants.ApiRouteAttachments)]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentService _attachmentService;

        public AttachmentController(
            IAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAttachmentAsync(Guid id)
        {
            var entity = await _attachmentService.GetAttachmentAsync(id);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAttachmentsAsync(
            [FromQuery] AttachmentsCriteria criteria)
        {
            var request = new Request<AttachmentsCriteria>(criteria);
            var status = await _attachmentService.GetAttachmentsAsync(request);
            return Ok(status);
        }

        [HttpPost]
        public async Task<IActionResult> UploadAttachmentsAsync(
            [FromBody] AttachmentUploadRequestsDto attachments)
        {
            var status = await _attachmentService.UploadAttachmentsAsync(attachments);
            return Ok(status);
        }

        [HttpPost]
        [Route("job")]
        public async Task<IActionResult> UploadAttachmentJobAsync(
            [FromBody] AttachmentUploadJobDto attachment)
        {
            var status = await _attachmentService.UploadAttachmentAsync(attachment);
            return Ok(status);
        }


        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var entity = await _attachmentService.DeleteAttachmentAsync(id);
            return Ok(entity);
        }
    }
}
