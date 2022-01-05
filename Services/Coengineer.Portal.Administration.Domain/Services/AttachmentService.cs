using System;
using System.Collections.Generic;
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
        private readonly IUserContextService _userContextService;

        public AttachmentService(
            AdministrationDbContext context,
            IMapper mapper,

            IEventBus eventBus,
            IBlobStorage blobStorage,
            IUserContextService userContextService)
            : base(context, mapper)
        {
            _mapper = mapper;
            _eventBus = eventBus;
            _blobStorage = blobStorage;
            _userContextService = userContextService;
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
            var storageData = await _blobStorage.GetContentAsync(new()
            {
                Name = attachment.SavedFileName,
                EntityType = attachment.EntityType
            });
            var attachmentDto = Mapper.Map<AttachmentDto>(attachment);
            var base64content = (storageData != null && storageData.Length > 0) ?
                Convert.ToBase64String(storageData) : null;
            attachmentDto.Content = base64content;

            return Response<AttachmentDto>.Success(attachmentDto);
        }

        public async Task<Response<List<AttachmentDto>>> GetAttachmentsAsync(Request<AttachmentsCriteria> request)
        {
            var queryRequest = new GetAttachmentsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<AttachmentDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var attachmentList = Mapper.Map<List<AttachmentDto>>(queryResult.Data);
            foreach (var attachment in attachmentList)
            {
                var storageData = await _blobStorage.GetContentAsync(new()
                {
                    Name = attachment.SavedFileName,
                    EntityType = attachment.EntityType

                });
                var base64content = (storageData != null && storageData.Length > 0) ?
                    Convert.ToBase64String(storageData) : null;
                attachment.Content = base64content;
            }

            return Response<List<AttachmentDto>>.Success(attachmentList);
        }

        public async Task<Response<AttachmentDto>> SaveAttachmentAsync(AttachmentSaveDto attachment)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(attachment);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<AttachmentDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            var attachmentIsForUpdate = attachment.Id.HasValue;
            if (attachmentIsForUpdate)
                return await UpdateEntityAsync<
                    Attachment,
                    AttachmentSaveDto,
                    AttachmentsCriteria,
                    AttachmentDto>(attachment.Id.Value, attachment);

            return await CreateEntityAsync<
                Attachment,
                AttachmentSaveDto,
                AttachmentDto>(attachment);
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
            var storageInfo = await _blobStorage.UploadAsync(new()
            {
                Name = attachment.SavedFileName,
                EntityType = attachment.EntityType
            },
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
            var base64content = (attachment.Content != null && attachment.Content.Length > 0) ?
                Convert.ToBase64String(attachment.Content) : null;
            mappedEntity.Content = base64content;

            return Response<AttachmentDto>.Success(mappedEntity);
        }

        public async Task<Response<List<AttachmentDto>>> UploadAttachmentsAsync(AttachmentUploadRequestsDto attachments)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(attachments);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<List<AttachmentDto>>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }
            var attachmentEntities = new List<AttachmentDto>();

            // Upload the attachment to the cloud and get the associated url for it
            foreach (var attachment in attachments.Attachments)
            {
                var storageInfo = await _blobStorage.UploadAsync(new()
                {
                    Name = attachment.SavedFileName,
                    EntityType = attachment.EntityType
                },
                attachment.Content);

                var attachmentCreate = Mapper.Map<Attachment>(attachment);
                attachmentCreate.FileUrl = storageInfo?.FileUrl ?? string.Empty;

                // Create the record information on database
                var createRequest = new CreateEntitiesCommand<Attachment>(DbContext, attachmentCreate);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    return Response<List<AttachmentDto>>.DatabaseRequestError(
                        createResult.ErrorMessage);
                }

                var createdRecord = createResult.Data.FirstOrDefault();
                var mappedEntity = _mapper.Map<AttachmentDto>(createdRecord);
                var base64content = (attachment.Content != null && attachment.Content.Length > 0) ?
                    Convert.ToBase64String(attachment.Content) : null;
                mappedEntity.Content = base64content;

                attachmentEntities.Add(mappedEntity);
            }

            return Response<List<AttachmentDto>>.Success(attachmentEntities);
        }

        public async Task<Response<JobSummaryDto>> UploadAttachmentAsync(
            AttachmentUploadJobDto attachmentRequest)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(attachmentRequest);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<JobSummaryDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            // Execute Corresponding Job
            var jobSummary = new JobSummaryDto()
            {
                JobId = attachmentRequest.JobId.Value,
                JobType = JobType.ReportAttachment,
                ReferenceObject = attachmentRequest.ReferenceObject
            };

            var userIdentity = _userContextService.Identity;
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(jobSummary.JobType, jobSummary.JobId)
                .UpdateReferenceObject(jobSummary.ReferenceObject)
                .UpdateUserInfo(userIdentity.UserId, userIdentity.FullName)
                .UpdateCompanyId(userIdentity.CompanyId);

            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentStart, 1))
                .NotifyJobStart();

            // Create the attachment
            var taskProcessor = jobProcess
                .GenerateTaskProcessor()
                .SetStatus(JobStatus.InProgress)
                .SetResourceId(attachmentRequest.EntityId);

            var mappedAttachment = _mapper.Map<AttachmentUploadDto>(attachmentRequest);
            var attachmentResult = await UploadAttachmentAsync(mappedAttachment);
            if (attachmentResult.Succeeded)
            {
                var jobInfo = new AttachmentJobInfo()
                {
                    FileName = attachmentResult.Data.FileName,
                    AttachmentId = attachmentResult.Data.Id
                };
                taskProcessor
                    .SetStatus(JobStatus.Completed)
                    .SetResourceObject(jobInfo);
            }
            else
            {
                var errorMessages = string.Join(",", attachmentResult.Errors?.Select(error => error.Message));
                taskProcessor
                    .SetStatus(JobStatus.Failed)
                    .SetInformation(errorMessages);
            }

            // Notify job completion
            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentEnd, 1))
                .NotifyJobEnd();

            return Response<JobSummaryDto>.Success(jobSummary);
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
            var deleteResult = await _blobStorage.DeleteAsync(new()
            {
                Name = attachment.SavedFileName,
                EntityType = attachment.EntityType
            });

            await DeleteEntityAsync<Attachment, AttachmentDto>(id);
            return Response<bool>.Success(deleteResult);
        }
    }
}
