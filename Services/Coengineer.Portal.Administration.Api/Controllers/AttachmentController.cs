using System;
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

        [HttpPost]
        public async Task<IActionResult> UploadAttachmentAsync(
            [FromBody] AttachmentUploadDto attachment)
        {
            var status = await _attachmentService.UploadAttachmentAsync(attachment);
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
