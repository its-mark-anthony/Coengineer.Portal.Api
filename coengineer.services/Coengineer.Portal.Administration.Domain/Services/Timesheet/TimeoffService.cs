using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimeoffService : EntityServiceBase<AdministrationDbContext>, ITimeoffService
    {
        private readonly IApprovalService _approvalService;
        private readonly IAttachmentService _attachmentService;

        private readonly ITimeoffListQuery _timeoffQuery;
        private readonly ITimeoffRangeListQuery _rangeListQuery;
        private readonly ITimeoffSaveCommand _saveCommand;
        private readonly ITimeoffStatusMonthQuery _statusMonthQuery;

        public TimeoffService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,
            ILogger<TimeoffService> logger,

            IApprovalService approvalService,
            IAttachmentService attachmentService,

            ITimeoffListQuery timeoffQuery,
            ITimeoffRangeListQuery rangeListQuery,
            ITimeoffSaveCommand saveCommand,
            ITimeoffStatusMonthQuery statusMonthQuery)
            : base(context, userContext, mapper, logger)
        {
            _approvalService = approvalService;
            _attachmentService = attachmentService;

            _timeoffQuery = timeoffQuery;
            _rangeListQuery = rangeListQuery;
            _saveCommand = saveCommand;
            _statusMonthQuery = statusMonthQuery;
        }

        public async Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(TimeoffsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<TimeoffListCriteria>(criteria);
                var timeoffs = await _timeoffQuery
                    .SetSorting(criteria.Sorting)
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _timeoffQuery.GetTotalCount();

                return Response<List<TimeoffDto>>.Success(timeoffs, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimeoffDto>>.BadRequestError(
                    $"Error while retrieving timeoffs.");
            }
        }

        public async Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(Guid id, EntityRetrievalOptionDto option = null)
        {
            try
            {
                var timeoffRange = _rangeListQuery
                    .GetQuery(new TimeoffRangeListCriteria
                    {
                        Id = id,
                        ShowAllByTenant = option?.ShowAllByTenant ?? false
                    })
                    .FirstOrDefault();

                // Get Attachments
                if (option == null || option.SkipAttachmentDownload == false)
                {
                    await GetRelatedAttachmentsAsync(timeoffRange);
                }

                return Response<TimeoffRangeDto>.Success(timeoffRange);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<TimeoffRangeDto>.BadRequestError(
                    $"Error while retrieving timeoff ranges with id {id}.");
            }
        }

        public async Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(TimeoffRangesCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<TimeoffRangeListCriteria>(criteria);
                var timeoffRanges = _rangeListQuery
                    .SetSorting(criteria.Sorting)
                    .GetQuery(listCriteria)
                    .ToList();
                var totalCount = _rangeListQuery.GetTotalCount();

                return Response<List<TimeoffRangeDto>>.Success(timeoffRanges, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimeoffRangeDto>>.BadRequestError(
                    $"Error while retrieving timeoff ranges.");
            }
        }

        public async Task<Response<List<TimeoffRangeDto>>> GetTimeoffWeekByDateAsync(
            string dateString,
            Guid? userId = null)
        {
            try
            {
                var weekRange = NodatimeUtility.GetWeekRangeByDate(NodatimeUtility.ConvertStringToInstant(dateString));
                var listCriteria = new TimeoffRangeListCriteria()
                {
                    StartDate = weekRange.StartDate,
                    EndDate = weekRange.EndDate,
                    UserId = userId ?? UserContext.UserId,
                };

                var timeoffRanges = _rangeListQuery.GetQuery(listCriteria).ToList();
                var totalCount = _rangeListQuery.GetTotalCount();

                return Response<List<TimeoffRangeDto>>.Success(timeoffRanges, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimeoffRangeDto>>.BadRequestError(
                    $"Error while retrieving timeoff ranges by date {dateString}.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
            Guid id,
            TimeoffRangeSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<TimeoffSaveCommandModel>(payload);
                commandModel.TimeoffRangeId = id;

                await _saveCommand.ExecuteAsync(commandModel);

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateSubmitRequest(
                        UserContext.UserId,
                        _saveCommand.GetResult().Id,
                        EntityType.Timeoff));

                var entityResult = _saveCommand.GetResult();

                // Upload Attachments
                await SaveRelatedAttachmentsAsync(entityResult, payload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch(Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating timeoff with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateTimeoffRangeAsync(TimeoffRangeSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<TimeoffSaveCommandModel>(payload);
                commandModel.UserId = UserContext.UserId;

                await _saveCommand.ExecuteAsync(commandModel);
                var entityResult = _saveCommand.GetResult();

                // Draft
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateDraftRequest(
                        UserContext.UserId,
                        entityResult.Id,
                        EntityType.Timeoff));
                // Submit
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateSubmitRequest(
                       UserContext.UserId,
                       entityResult.Id,
                       EntityType.Timeoff));

                // Upload Attachments
                await UploadRelatedAttachmentsAsync(entityResult.Id, payload.Attachments);

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating timeoff.");
            }
        }

        public async Task<Response<List<TimeoffStatusDto>>> GetTimeoffStatusMonthAsync(TimeoffStatusCriteriaDto criteria)
        {
            try
            {
                if (criteria.ShowAllUsers && !UserContext.HasPermission(PermissionCode.TimesheetViewOtherUsers))
                    return Response<List<TimeoffStatusDto>>.ForbiddenRequestError(
                        Resource.GetString(CoreResource.RequestUnauthorized));

                var listCriteria = Mapper.Map<TimeoffStatusMonthCriteria>(criteria);
                var timeoffRanges = _statusMonthQuery
                .GetQuery(listCriteria)
                .ToList();
                var totalCount = _statusMonthQuery.GetTotalCount();

                return Response<List<TimeoffStatusDto>>.Success(timeoffRanges, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TimeoffStatusDto>>.BadRequestError(
                    $"Error while retrieving timeoff summary.");
            }
        }

        #region Helper Methods
        private async Task GetRelatedAttachmentsAsync(TimeoffRangeDto timeoffRange)
        {
            if (Equals(timeoffRange, null))
                return;

            var attachmentResponse = await _attachmentService.GetAttachmentsAsync(
                new AttachmentsCriteriaDto
                {
                        EntityId = timeoffRange.Id,
                        EntityType = AttachmentEntityType.Timeoff,
                });

            timeoffRange.Attachments = attachmentResponse.Data;
        }

        private async Task UploadRelatedAttachmentsAsync(
            Guid? timeoffRangeId,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            if (Equals(timeoffRangeId, null) ||
                attachments.IsNullOrEmpty())
                return;

            var saveAttachments = attachments
                .Where(entity => !entity.IsExisting)
                .Select(file => new AttachmentUploadDto()
                {
                    EntityId = timeoffRangeId.Value,
                    EntityType = AttachmentEntityType.Timeoff,
                    FileName = file.FileName,
                    SavedFileName = CommonUtility.AddTimeStamp(file.FileName),
                    Content = file.HasContent ?
                        Convert.FromBase64String(file.Base64Contents) : null
                });

            if (!saveAttachments.IsNullOrEmpty())
                await _attachmentService.UploadAttachmentsAsync(
                    new AttachmentUploadRequestsDto() { Attachments = saveAttachments });
        }

        private async Task SaveRelatedAttachmentsAsync(
            TimeoffRange timeoffRange,
            IEnumerable<AttachmentRequestDto> attachments)
        {
            // Determine removed attachments
            var allAttachments = timeoffRange?.Attachments;
            var removeAttachments = allAttachments?.Where(source => !attachments.IsNullOrEmpty() ?
                !attachments.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await _attachmentService.DeleteAttachmentAsync(record.Id);

            await UploadRelatedAttachmentsAsync(timeoffRange.Id, attachments);
        }
        #endregion
    }
}
