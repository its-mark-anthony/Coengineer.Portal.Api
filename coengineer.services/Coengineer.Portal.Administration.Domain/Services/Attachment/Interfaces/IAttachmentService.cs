using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IAttachmentService : IEntityServiceBase
    {
        Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id);

        Task<Response<List<AttachmentDto>>> GetAttachmentsAsync(AttachmentsCriteriaDto criteria);

        Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto attachment);

        Task<Response<JobSummaryDto>> UploadAttachmentsAsync(AttachmentUploadRequestsDto attachment);

        Task<Response<bool>> DeleteAttachmentAsync(Guid id);

        Task<Response<AttachmentDto>> DownloadAttachmentsAsync(DownloadZipAttachmentsCriteriaDto criteria);
    }
}
