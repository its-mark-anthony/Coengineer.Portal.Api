using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IAttachmentService : IEntityServiceBase
    {
        Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id);

        Task<Response<List<AttachmentDto>>> GetAttachmentsAsync(Request<AttachmentsCriteria> request);

        Task<Response<AttachmentDto>> SaveAttachmentAsync(AttachmentSaveDto attachment);

        Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto attachment);

        Task<Response<List<AttachmentDto>>> UploadAttachmentsAsync(AttachmentUploadRequestsDto attachment);

        Task<Response<JobSummaryDto>> UploadAttachmentAsync(AttachmentUploadJobDto attachment);

        Task<Response<bool>> DeleteAttachmentAsync(Guid id);
    }
}
