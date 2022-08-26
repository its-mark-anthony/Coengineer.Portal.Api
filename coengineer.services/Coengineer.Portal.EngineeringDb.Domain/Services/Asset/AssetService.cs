using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public class AssetService
        : EntityServiceBase<EngineeringDbContext>, IAssetService
    {
        private readonly IAssetListQuery _assetListQuery;
        private readonly IAssetCreateCommand _createCommand;
        private readonly IAssetUpdateCommand _updateCommand;
        private readonly IDeviceReferenceDocumentCreateCommand _deviceRefDocCreateCommand;
        private readonly IDeviceIoCreateCommand _deviceIoCreateCommand;

        public AssetService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<AssetService> logger,
            IAssetListQuery assetQuery,
            IAssetCreateCommand createCommand,
            IAssetUpdateCommand updateCommand,
            IDeviceReferenceDocumentCreateCommand deviceRefDocCreateCommand,
            IDeviceIoCreateCommand deviceIoCreateCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _assetListQuery = assetQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deviceRefDocCreateCommand = deviceRefDocCreateCommand;
            _deviceIoCreateCommand = deviceIoCreateCommand;
        }

        public async Task<Response<List<DeviceDto>>> GetAssetsAsync(AssetCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<AssetCriteria>(criteria);
                var assets = await _assetListQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _assetListQuery.GetTotalCount();

                return Response<List<DeviceDto>>.Success(assets, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceDto>>.BadRequestError(
                    $"Error while retrieving devices.");
            }
        }

        public async Task<Response<DeviceDto>> GetAssetAsync(Guid id)
        {
            try
            {
                var asset = await _assetListQuery
                    .GetQuery(new AssetCriteria() { Id = id, GetById = true })
                    .ToListAsync();

                var mappedEntity = asset.FirstOrDefault();
                return Response<DeviceDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<DeviceDto>.BadRequestError(
                    $"Error while retrieving device with id {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateAssetAsync(AssetCreateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<AssetCreateCommandModel>(payload);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating asset.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateAssetAsync(Guid id, AssetUpdateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<AssetUpdateCommandModel>(payload);
                commandModel.DeviceId = id;
                await _updateCommand.ExecuteAsync(commandModel);

                var entityResult = _updateCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating asset with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchAssetAsync(Guid id, AssetPatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<Device>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching asset with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateAssetReferenceDocumentAsync(
            Guid id,
            DeviceReferenceDocumentSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<DeviceReferenceDocumentCreateCommandModel>(payload);
                commandModel.DeviceId = id;

                await _deviceRefDocCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _deviceRefDocCreateCommand.GetResult();
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating asset reference document.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateAssetIoAsync(
            Guid id, DeviceIoSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<DeviceIoCreateCommandModel>(payload);
                commandModel.DeviceId = id;

                await _deviceIoCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _deviceRefDocCreateCommand.GetResult();
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating asset io.");
            }
        }
    }
}
