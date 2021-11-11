using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IAttachmentService : IEntityServiceBase
    {
        Task<Response<AttachmentDto>> SearchAttachmentsAsync(Request<AttachmentsCriteria> criteria);

        Task<Response<List<AttachmentDto>>> DispatchAttachmentActionAsync(AttachmentActionRequestDto request);
    }
}
