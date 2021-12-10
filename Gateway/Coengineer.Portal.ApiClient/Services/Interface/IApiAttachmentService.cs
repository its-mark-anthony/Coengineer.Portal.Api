using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiAttachmentService : IApiClientBase
    {
        Task<Response<List<AttachmentDto>>> GetAttachmentsAsync(AttachmentsCriteriaDto criteria);

        Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id);

        Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto attachment);

        Task<Response<List<AttachmentDto>>> UploadAttachmentsAsync(AttachmentUploadRequestsDto attachments);

        Task<Response<JobSummaryDto>> UploadAttachmentAsync(AttachmentUploadJobDto attachment);

        Task<Response<AttachmentDto>> DeleteAttachmentAsync(Guid id);
    }
}
