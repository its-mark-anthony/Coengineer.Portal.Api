using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Storage;

namespace Coengineer.Portal.Administration.Domain
{
    public class AttachmentService : EntityServiceBase<AdministrationDbContext>, IAttachmentService
    {
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;
        private readonly IBlobStorage _blobStorage;

        public AttachmentService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus,
            IBlobStorage blobStorage)
            : base(context, mapper)
        {
            _mapper = mapper;
            _eventBus = eventBus;
            _blobStorage = blobStorage;
        }

        public async Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id)
        {
            var criteria = new AttachmentsCriteria() { Id = id };
            var request = new Request<AttachmentsCriteria>(criteria);
            var queryRequest = new GetAttachmentsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                return Response<AttachmentDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var attachment = queryResult.Data.FirstOrDefault();
            var storageData = await _blobStorage.GetContentAsync(attachment.FileUrl);
            var attachmentDto = Mapper.Map<AttachmentDto>(attachment);
            attachmentDto.Content = storageData;

            return Response<AttachmentDto>.Success(attachmentDto);
        }

        public async Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto attachment)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(attachment);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<AttachmentDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            // Upload the attachment to the cloud and get the associated url for it
            var storageInfo = await _blobStorage.UploadAsync(
                attachment.FileName,
                attachment.Content);
            var attachmentCreate = Mapper.Map<Attachment>(attachment);
            attachmentCreate.FileUrl = storageInfo.FileUrl;

            // Create the record information on database
            var createRequest = new CreateEntitiesCommand<Attachment>(DbContext, attachmentCreate);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                return Response<AttachmentDto>.DatabaseRequestError(
                    createResult.ErrorMessage);
            }

            var createdRecord = createResult.Data.FirstOrDefault();
            var mappedEntity = _mapper.Map<AttachmentDto>(createdRecord);
            mappedEntity.Content = attachment.Content;

            return Response<AttachmentDto>.Success(mappedEntity);
        }

        public async Task<Response<JobSummaryDto>> UploadAttachmentAsync(
            AttachmentUploadJobDto attachment)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(attachment);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<JobSummaryDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            var userContext = await UserContext.GetInstanceAsync();
            var attachmentEvent = new UploadAttachmentEvent()
            {
                ExecutorUserId = userContext.UserId,
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = attachment.ReferenceObject
                }
            };
            _eventBus.Publish(attachmentEvent);

            return Response<JobSummaryDto>.Success(attachmentEvent.JobDataSummary);
        }

        public async Task<Response<bool>> DeleteAttachmentAsync(Guid id)
        {
            // Get the attachment to delete
            var criteria = new AttachmentsCriteria() { Id = id };
            var request = new Request<AttachmentsCriteria>(criteria);
            var queryRequest = new GetAttachmentsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                return Response<bool>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            // Delete the data from CDN Storage
            var attachment = queryResult.Data.FirstOrDefault();
            var deleteResult = await _blobStorage.DeleteAsync(attachment.FileUrl);

            await DeleteEntityAsync<Attachment, AttachmentDto>(id);
            return Response<bool>.Success(deleteResult);
        }
    }
}
