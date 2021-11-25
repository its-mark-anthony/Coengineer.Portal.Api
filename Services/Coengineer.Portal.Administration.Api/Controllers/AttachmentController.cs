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

        //[HttpGet]
        //[Route("{id}")]
        //public async Task<IActionResult> GetAttachmentsAsync(
        //    [FromQuery] AttachmentsCriteria criteria)
        //{
        //    var request = new Request<AttachmentsCriteria>(criteria);
        //    var status = await _attachmentService.SearchAttachmentsAsync(request);
        //    return Ok(status);
        //}

        //[HttpPost]
        //[Route("action")]
        //public async Task<IActionResult> DispatchApprovalActionAsync([FromBody] AttachmentActionRequestDto request)
        //{
        //    var status = await _attachmentService.DispatchAttachmentActionAsync(request);
        //    return Ok(status);
        //}
    }
}
