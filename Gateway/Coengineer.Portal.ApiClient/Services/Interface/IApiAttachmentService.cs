using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiAttachmentService : IApiClientBase
    {
        Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id);

        Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto attachment);

        Task<Response<JobSummaryDto>> UploadAttachmentAsync(AttachmentUploadJobDto attachment);

        Task<Response<AttachmentDto>> DeleteAttachmentAsync(Guid id);
    }
}
