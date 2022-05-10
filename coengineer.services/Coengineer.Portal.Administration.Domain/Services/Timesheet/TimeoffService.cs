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

namespace Coengineer.Portal.Administration.Domain
{
    public class TimeoffService : EntityServiceBase<AdministrationDbContext>, ITimeoffService
    {
        private readonly IApprovalService _approvalService;

        private readonly ITimeoffListQuery _timeoffQuery;
        private readonly ITimeoffRangeListQuery _rangeListQuery;
        private readonly ITimeoffCreateCommand _createCommand;
        private readonly ITimeoffUpdateCommand _updateCommand;

        public TimeoffService(
            AdministrationDbContext context,
            IUserContext userContext,
            IMapper mapper,
            ILogger<TimeoffService> logger,
            IApprovalService approvalService,

            ITimeoffListQuery timeoffQuery,
            ITimeoffRangeListQuery rangeListQuery,
            ITimeoffCreateCommand createCommand,
            ITimeoffUpdateCommand updateCommand)
            : base(context, userContext, mapper, logger)
        {
            _approvalService = approvalService;

            _timeoffQuery = timeoffQuery;
            _rangeListQuery = rangeListQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
        }

        public async Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(TimeoffsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<TimeoffListCriteria>(criteria);
                var timeoffs = await Task.Run(() => _timeoffQuery.GetQuery(listCriteria).ToList());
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

        public async Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(Guid id)
        {
            try
            {
                var timeoffRange = await Task.Run(() => _rangeListQuery
                .GetQuery(new TimeoffRangeListCriteria { Id = id } )
                .FirstOrDefault());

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
                var timeoffRanges = await Task.Run(() => _rangeListQuery
                .GetQuery(listCriteria)
                .ToList());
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

        public async Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
            Guid id,
            TimeoffRangeUpdateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<TimeoffUpdateCommandModel>(payload);
                commandModel.TimeoffRangeId = id;

                await _updateCommand.ExecuteAsync(commandModel);

                // Dispatch Draft Approval History
                await _approvalService.DispatchApprovalActionAsync(
                    ApprovalActionRequestDto.CreateSubmitRequest(
                        UserContext.UserId,
                        _updateCommand.GetResult().Id,
                        EntityType.Timeoff));

                var entityResult = _updateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch(DatabaseAccessException ex)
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

        public async Task<Response<IdResponseDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<TimeoffCreateCommandModel>(payload);
                commandModel.UserId = UserContext.UserId;
                await _createCommand.ExecuteAsync(commandModel);
                var entityResult = _createCommand.GetResult();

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

                return Response<IdResponseDto>.Success(entityResult);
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
    }
}
