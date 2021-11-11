using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class AttachmentService : EntityServiceBase<AdministrationDbContext>, IAttachmentService
    {
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;

        public AttachmentService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus)
            : base(context, mapper)
        {
            _mapper = mapper;
            _eventBus = eventBus;
        }

        public async Task<Response<List<AttachmentDto>>> DispatchAttachmentActionAsync(AttachmentActionRequestDto request)
        {
            // TODO: Checking based on the Frontend and CDN, should re-create attachments on DB or check and match by ID

            // Get the attachment by the Entity Ids
            var getAttachmentCriteria = new AttachmentsCriteria() { EntityId = request.EntityId, EntityType = request.EntityType };
            var getAttachmentQuery = new GetAttachmentsQuery(DbContext, new Request<AttachmentsCriteria>(getAttachmentCriteria));
            var getAttachmentResponse = await getAttachmentQuery.ExecuteQueryAsync();
            if (getAttachmentResponse.Failed)
            {
                return Response<List<AttachmentDto>>.DatabaseRequestError(getAttachmentResponse.ErrorMessage);
            }

            // Delete the attachments
            var deleteAttachmentPayload = getAttachmentResponse.Data;
            var deleteAttachmentRequest = new DeleteEntitiesCommand<Attachment>(DbContext, deleteAttachmentPayload.ToArray());
            var deleteAttachmentResponse = await deleteAttachmentRequest.ExecuteAsync();
            if (deleteAttachmentResponse.Failed )
            {
                return Response<List<AttachmentDto>>.DatabaseRequestError(deleteAttachmentResponse.ErrorMessage);
            }

            // Create the attachments
            var createAttachmentPayload = _mapper.Map<IEnumerable<Attachment>>(request.Attachments);
            foreach(var attachment in createAttachmentPayload)
            {
                attachment.Id = Guid.Empty;
                attachment.EntityId = request.EntityId;
                attachment.EntityType = request.EntityType;
            }

            var createAttachmentRequest = new CreateEntitiesCommand<Attachment>(DbContext, createAttachmentPayload.ToArray());
            var createAttachmentResponse = await createAttachmentRequest.ExecuteAsync();
            if (createAttachmentResponse.Failed)
            {
                return Response<List<AttachmentDto>>.DatabaseRequestError(createAttachmentResponse.ErrorMessage);
            }

            var attachmentDto = Mapper.Map<List<AttachmentDto>>(createAttachmentResponse.Data);
            return Response<List<AttachmentDto>>.Success(attachmentDto);
        }

        public async Task<Response<AttachmentDto>> SearchAttachmentsAsync(Request<AttachmentsCriteria> criteria)
        {
            var query = new GetAttachmentsQuery(DbContext, criteria);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                return Response<AttachmentDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedResult = Mapper.Map<AttachmentDto>(response.Data.FirstOrDefault());
            return Response<AttachmentDto>.Success(mappedResult, response.TotalCount);
        }
    }
}
