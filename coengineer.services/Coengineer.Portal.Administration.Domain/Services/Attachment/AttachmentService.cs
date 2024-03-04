using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class AttachmentService : EntityServiceBase<AdministrationDbContext>, IAttachmentService
    {
        private readonly IEventBus _eventBus;
        private readonly IBlobStorage _blobStorage;
        private readonly IAttachmentListQuery _attachmentQuery;
        private readonly IAttachmentSaveCommand _saveCommand;
        private readonly IAttachmentDeleteCommand _deleteCommand;

        public AttachmentService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<AttachmentService> logger,
            IEventBus eventBus,

            IBlobStorage blobStorage,
            IAttachmentListQuery attachmentQuery,
            IAttachmentSaveCommand saveCommand,
            IAttachmentDeleteCommand deleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _eventBus = eventBus;

            _blobStorage = blobStorage;
            _attachmentQuery = attachmentQuery;
            _saveCommand = saveCommand;
            _deleteCommand = deleteCommand;
        }

        public async Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id)
        {
            try
            {
                var attachment = await _attachmentQuery
                    .GetQuery(new AttachmentListCriteria { Id = id })
                    .FirstOrDefaultAsync();
                var storageData = await _blobStorage.GetContentAsync(new()
                {
                    Name = attachment.SavedFileName,
                    EntityType = attachment.EntityType
                });
                var base64content = (storageData != null && storageData.Length > 0) ?
                     Convert.ToBase64String(storageData) : null;
                attachment.Content = base64content;

                return Response<AttachmentDto>.Success(attachment);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<AttachmentDto>.BadRequestError(
                    $"Error while retrieving attachment with id: {id}.");
            }
        }

        public async Task<Response<List<AttachmentDto>>> GetAttachmentsAsync(AttachmentsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<AttachmentListCriteria>(criteria);
                var attachments = await _attachmentQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _attachmentQuery.GetTotalCount();

                foreach (var attachment in attachments)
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

                return Response<List<AttachmentDto>>.Success(attachments, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<AttachmentDto>>.BadRequestError(
                    $"Error while retrieving attachments.");
            }
        }

        public async Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto uploadPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(uploadPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<AttachmentDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                // Upload the attachment to the cloud and get the associated url for it
                var storageInfo = await _blobStorage.UploadAsync(new BlobStorageFile
                {
                    Name = uploadPayload.SavedFileName,
                    EntityType = uploadPayload.EntityType
                },
                uploadPayload.Content);
                if (!storageInfo.Succeeded)
                {
                    var message = $"Error uploading attachment to the cloud. Filename:{uploadPayload.FileName}";
                    Logger.LogError("{error_message}", message);
                    return Response<AttachmentDto>.UnprocessableEntityError(new Error(ErrorCode.UnprocessableEntity, message));
                }

                var commandModel = Mapper.Map<AttachmentSaveCommandModel>(uploadPayload);
                commandModel.FileUrl = storageInfo.FileUrl;
                await _saveCommand.ExecuteAsync(commandModel);

                var entityResult = _saveCommand.GetResult();
                var base64content = (uploadPayload.Content != null && uploadPayload.Content.Length > 0) ?
                    Convert.ToBase64String(uploadPayload.Content) : null;
                entityResult.Content = base64content;

                return Response<AttachmentDto>.Success(entityResult);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<AttachmentDto>.BadRequestError(
                    $"Error while creating the attachment.");
            }
        }

        public async Task<Response<JobSummaryDto>> UploadAttachmentsAsync(AttachmentUploadRequestsDto request)
        {
            var eventPayload = new SaveAttachmentEvent()
            {
                ExecutorUserId = UserContext.UserId,
                CompanyId = UserContext.CompanyId,
                Requests = request.Attachments,
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.Attachment,
                    ReferenceObject = request.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            return Response<JobSummaryDto>.Success(eventPayload.JobDataSummary);
        }

        public async Task<Response<bool>> DeleteAttachmentAsync(Guid id)
        {
            try
            {
                var attachmentResponse = await GetAttachmentAsync(id);

                // Delete the data from CDN Storage
                var deleteResult = await _blobStorage.DeleteAsync(new()
                {
                    Name = attachmentResponse.Data.SavedFileName,
                    EntityType = attachmentResponse.Data.EntityType
                });

                var commandModel = new AttachmentDeleteCommandModel() { AttachmentId = id };
                await _deleteCommand.ExecuteAsync(commandModel);

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting procurement line item with id: {id}.");
            }
        }

        public async Task<Response<AttachmentDto>> DownloadAttachmentsAsync(DownloadZipAttachmentsCriteriaDto criteria)
        {
            var attachments = await GetAttachmentsAsync(new AttachmentsCriteriaDto
            {
                EntityId = criteria.EntityId,
                EntityType = criteria.EntityType
            });
            if(!attachments.Succeeded || attachments.Data.IsNullOrEmpty())
            {
                Logger.LogError($"Failed to download attachments for exporting zip.");
                return Response<AttachmentDto>.BadRequestError(attachments.Errors.ToArray());
            }

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var attachment in attachments.Data)
                    {
                        var fileInArchive = archive.CreateEntry(attachment.FileName, CompressionLevel.Optimal);
                        using var entryStream = fileInArchive.Open();
                        using (var fileToCompressStream = new MemoryStream(Convert.FromBase64String(attachment.Content)))
                        {
                            fileToCompressStream.CopyTo(entryStream);
                        }
                    }
                }

                return Response<AttachmentDto>.Success(new AttachmentDto
                {
                    FileName = CommonUtility.AddTimeStamp($"{criteria.FileName}.zip"),
                    Content = Convert.ToBase64String(memoryStream.ToArray()),
                    EntityId = criteria.EntityId,
                    EntityType = criteria.EntityType
                });
            };
        }
    }
}
