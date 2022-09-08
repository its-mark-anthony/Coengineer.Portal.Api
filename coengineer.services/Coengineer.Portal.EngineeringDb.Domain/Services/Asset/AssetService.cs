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
        private readonly ITagCreateCommand _tagCreateCommand;
        private readonly IDeviceTypeCreateCommand _typeCreateCommand;
        private readonly IDeviceTypeIoCreateCommand _typeIoCreateCommand;
        private readonly IDeviceModelCreateCommand _modelCreateCommand;
        private readonly IJunctionBoxNumberCreateCommand _junctionCreateCommand;
        private readonly IManufacturerCreateCommand _manufacturerCreateCommand;
        private readonly IReferenceDocumentCreateCommand _documentCreateCommand;
        private readonly IReferenceDocumentTypeCreateCommand _documentTypeCreateCommand;
        private readonly IServiceZoneCreateCommand _zoneCreateCommand;
        private readonly ISkidNumberCreateCommand _skidCreateCommand;
        private readonly IStandNumberCreateCommand _standCreateCommand;
        private readonly ISubsystemCreateCommand _subsystemCreateCommand;
        private readonly ISystemCreateCommand _systemCreateCommand;

        public AssetService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<AssetService> logger,
            IAssetListQuery assetQuery,
            IAssetCreateCommand createCommand,
            IAssetUpdateCommand updateCommand,
            IDeviceReferenceDocumentCreateCommand deviceRefDocCreateCommand,
            ITagCreateCommand tagCreateCommand,
            IDeviceTypeCreateCommand typeCreateCommand,
            IDeviceTypeIoCreateCommand typeIoCreateCommand,
            IDeviceModelCreateCommand modelCreateCommand,
            IJunctionBoxNumberCreateCommand junctionCreateCommand,
            IManufacturerCreateCommand manufacturerCreateCommand,
            IReferenceDocumentCreateCommand documentCreateCommand,
            IReferenceDocumentTypeCreateCommand documentTypeCreateCommand,
            IServiceZoneCreateCommand zoneCreateCommand,
            ISkidNumberCreateCommand skidCreateCommand,
            IStandNumberCreateCommand standCreateCommand,
            ISubsystemCreateCommand subsystemCreateCommand,
            ISystemCreateCommand systemCreateCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _assetListQuery = assetQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deviceRefDocCreateCommand = deviceRefDocCreateCommand;
            _tagCreateCommand = tagCreateCommand;
            _typeCreateCommand = typeCreateCommand;
            _typeIoCreateCommand = typeIoCreateCommand;
            _modelCreateCommand = modelCreateCommand;
            _junctionCreateCommand = junctionCreateCommand;
            _manufacturerCreateCommand = manufacturerCreateCommand;
            _documentCreateCommand = documentCreateCommand;
            _documentTypeCreateCommand = documentTypeCreateCommand;
            _zoneCreateCommand = zoneCreateCommand;
            _skidCreateCommand = skidCreateCommand;
            _standCreateCommand = standCreateCommand;
            _subsystemCreateCommand = subsystemCreateCommand;
            _systemCreateCommand = systemCreateCommand;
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

        public async Task<Response<IdResponseDto>> CreateTagAsync(TagSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<TagCreateCommandModel>(payload);
                await _tagCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _tagCreateCommand.GetResult();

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
                    $"Error while creating tag.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateDeviceTypeIoAsync(
            Guid id, DeviceTypeIoSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<DeviceTypeIoCreateCommandModel>(payload);
                commandModel.DeviceTypeId = id;

                await _typeIoCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _deviceRefDocCreateCommand.GetResult();
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating device type io.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateDeviceTypeAsync(DeviceTypeSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<DeviceTypeCreateCommandModel>(payload);
                await _typeCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _typeCreateCommand.GetResult();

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
                    $"Error while creating device type.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateDeviceModelAsync(DeviceModelSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<DeviceModelCreateCommandModel>(payload);
                await _modelCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _modelCreateCommand.GetResult();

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
                    $"Error while creating device model.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateManufacturerAsync(ManufacturerSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ManufacturerCreateCommandModel>(payload);
                await _manufacturerCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _manufacturerCreateCommand.GetResult();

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
                    $"Error while creating manufacturer.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateJunctionBoxNumberAsync(JunctionBoxNumberSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<JunctionBoxNumberCreateCommandModel>(payload);
                await _junctionCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _junctionCreateCommand.GetResult();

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
                    $"Error while creating junction box number.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateReferenceDocumentAsync(ReferenceDocumentSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ReferenceDocumentCreateCommandModel>(payload);
                await _documentCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _documentCreateCommand.GetResult();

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
                    $"Error while creating reference document.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateReferenceDocumentTypeAsync(ReferenceDocumentTypeSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ReferenceDocumentTypeCreateCommandModel>(payload);
                await _documentTypeCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _documentTypeCreateCommand.GetResult();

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
                    $"Error while creating reference document type.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateServiceZoneAsync(ServiceZoneSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ServiceZoneCreateCommandModel>(payload);
                await _zoneCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _zoneCreateCommand.GetResult();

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
                    $"Error while creating service zone.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateSkidNumberAsync(SkidNumberSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<SkidNumberCreateCommandModel>(payload);
                await _skidCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _skidCreateCommand.GetResult();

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
                    $"Error while creating skid number.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateStandNumberAsync(StandNumberSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<StandNumberCreateCommandModel>(payload);
                await _standCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _standCreateCommand.GetResult();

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
                    $"Error while creating stand number.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateSubsystemCodeAsync(SubsystemCodeSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<SubsystemCreateCommandModel>(payload);
                await _subsystemCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _subsystemCreateCommand.GetResult();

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
                    $"Error while creating subsystem code.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateSystemCodeAsync(SystemCodeSaveDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<SystemCreateCommandModel>(payload);
                await _systemCreateCommand.ExecuteAsync(commandModel);

                var entityResult = _systemCreateCommand.GetResult();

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
                    $"Error while creating system code.");
            }
        }
    }
}
