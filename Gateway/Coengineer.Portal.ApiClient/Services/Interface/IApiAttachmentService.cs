using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiAttachmentService : IApiClientBase
    {
        Task<Response<List<AttachmentDto>>> DispatchAttachmentActionAsync(
             AttachmentActionRequestDto request);

        Task<Response<List<AttachmentDto>>> SearchAttachmentsAsync(
            AttachmentsCriteria criteria);
    }
}
