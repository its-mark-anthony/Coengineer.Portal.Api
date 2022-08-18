using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public class LookupService
        : EntityServiceBase<EngineeringDbContext>, ILookupService
    {
        private readonly IAssetListQuery _assetListQuery;
        private readonly ITagListQuery _tagListQuery;
        private readonly IDeviceTypeListQuery _typeListQuery;
        private readonly IDeviceModelListQuery _modelListQuery;
        private readonly IManufacturerListQuery _manufacturerListQuery;
        private readonly IJunctionBoxNumberListQuery _junctionListQuery;
        private readonly IReferenceDocumentListQuery _documentListQuery;
        private readonly IReferenceDocumentTypeListQuery _documentTypeListQuery;
        private readonly IServiceZoneListQuery _zoneListQuery;
        private readonly IStandNumberListQuery _standListQuery;
        private readonly ISkidNumberListQuery _skidListQuery;
        private readonly ISubsystemCodeListQuery _subsystemListQuery;
        private readonly ISystemCodeListQuery _systemListQuery;

        public LookupService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<LookupService> logger,
            IAssetListQuery assetQuery,
            ITagListQuery tagListQuery,
            IDeviceTypeListQuery typeListQuery,
            IDeviceModelListQuery modelListQuery,
            IManufacturerListQuery manufacturerListQuery,
            IJunctionBoxNumberListQuery junctionListQuery,
            IReferenceDocumentListQuery documentListQuery,
            IReferenceDocumentTypeListQuery documentTypeListQuery,
            IServiceZoneListQuery zoneListQuery,
            IStandNumberListQuery standListQuery,
            ISkidNumberListQuery skidListQuery,
            ISubsystemCodeListQuery subsystemListQuery,
            ISystemCodeListQuery systemListQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _assetListQuery = assetQuery;
            _tagListQuery = tagListQuery;
            _typeListQuery = typeListQuery;
            _modelListQuery = modelListQuery;
            _manufacturerListQuery = manufacturerListQuery;
            _junctionListQuery = junctionListQuery;
            _documentListQuery = documentListQuery;
            _documentTypeListQuery = documentTypeListQuery;
            _zoneListQuery = zoneListQuery;
            _standListQuery = standListQuery;
            _skidListQuery = skidListQuery;
            _subsystemListQuery = subsystemListQuery;
            _systemListQuery = systemListQuery;
        }

        public async Task<Response<List<DeviceDto>>> GetAssetsAsync()
        {
            try
            {
                var assetOptions = await _assetListQuery.GetQuery(new AssetCriteria()).ToListAsync();
                var totalCount = _assetListQuery.GetTotalCount();

                return Response<List<DeviceDto>>.Success(assetOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceDto>>.BadRequestError(
                    $"Error while retrieving asset options.");
            }
        }

        public async Task<Response<List<DeviceModelDto>>> GetDeviceModelsAsync()
        {
            try
            {
                var modelOptions = await _modelListQuery.GetQuery(new DeviceModelCriteria()).ToListAsync();
                var totalCount = _modelListQuery.GetTotalCount();

                return Response<List<DeviceModelDto>>.Success(modelOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceModelDto>>.BadRequestError(
                    $"Error while retrieving model options.");
            }
        }

        public async Task<Response<List<TagDto>>> GetTagsAsync()
        {
            try
            {
                var tagOptions = await _tagListQuery.GetQuery(new TagCriteria()).ToListAsync();
                var totalCount = _tagListQuery.GetTotalCount();

                return Response<List<TagDto>>.Success(tagOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<TagDto>>.BadRequestError(
                    $"Error while retrieving tag options.");
            }
        }

        public async Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync()
        {
            try
            {
                var typeOptions = await _typeListQuery.GetQuery(new DeviceTypeCriteria()).ToListAsync();
                var totalCount = _typeListQuery.GetTotalCount();

                return Response<List<DeviceTypeDto>>.Success(typeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceTypeDto>>.BadRequestError(
                    $"Error while retrieving type options.");
            }
        }

        public async Task<Response<List<JunctionBoxNumberDto>>> GetJunctionBoxNumbersAsync()
        {
            try
            {
                var junctionOptions = await _junctionListQuery.GetQuery(new JunctionBoxNumberCriteria()).ToListAsync();
                var totalCount = _junctionListQuery.GetTotalCount();

                return Response<List<JunctionBoxNumberDto>>.Success(junctionOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<JunctionBoxNumberDto>>.BadRequestError(
                    $"Error while retrieving junction box number options.");
            }
        }

        public async Task<Response<List<ManufacturerDto>>> GetManufacturersAsync()
        {
            try
            {
                var manufacturerOptions = await _manufacturerListQuery.GetQuery(new ManufacturerCriteria()).ToListAsync();
                var totalCount = _manufacturerListQuery.GetTotalCount();

                return Response<List<ManufacturerDto>>.Success(manufacturerOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ManufacturerDto>>.BadRequestError(
                    $"Error while retrieving manufacturer options.");
            }
        }

        public async Task<Response<List<ReferenceDocumentDto>>> GetReferenceDocumentsAsync
            (ReferenceDocumentCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ReferenceDocumentCriteria>(criteria);
                var documentOptions = await _documentListQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _documentListQuery.GetTotalCount();

                return Response<List<ReferenceDocumentDto>>.Success(documentOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ReferenceDocumentDto>>.BadRequestError(
                    $"Error while retrieving reference document options.");
            }
        }

        public async Task<Response<List<ReferenceDocumentTypeDto>>> GetReferenceDocumentTypesAsync()
        {
            try
            {
                var documentTypeOptions = await _documentTypeListQuery.GetQuery(new ReferenceDocumentTypeCriteria()).ToListAsync();
                var totalCount = _documentTypeListQuery.GetTotalCount();

                return Response<List<ReferenceDocumentTypeDto>>.Success(documentTypeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ReferenceDocumentTypeDto>>.BadRequestError(
                    $"Error while retrieving reference document type options.");
            }
        }

        public async Task<Response<List<ServiceZoneDto>>> GetServiceZonesAsync()
        {
            try
            {
                var zoneTypeOptions = await _zoneListQuery.GetQuery(new ServiceZoneCriteria()).ToListAsync();
                var totalCount = _zoneListQuery.GetTotalCount();

                return Response<List<ServiceZoneDto>>.Success(zoneTypeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ServiceZoneDto>>.BadRequestError(
                    $"Error while retrieving service zone options.");
            }
        }

        public async Task<Response<List<SkidNumberDto>>> GetSkidNumbersAsync()
        {
            try
            {
                var skidTypeOptions = await _skidListQuery.GetQuery(new SkidNumberCriteria()).ToListAsync();
                var totalCount = _skidListQuery.GetTotalCount();

                return Response<List<SkidNumberDto>>.Success(skidTypeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SkidNumberDto>>.BadRequestError(
                    $"Error while retrieving skid number options.");
            }
        }

        public async Task<Response<List<StandNumberDto>>> GetStandNumbersAsync()
        {
            try
            {
                var standTypeOptions = await _standListQuery.GetQuery(new StandNumberCriteria()).ToListAsync();
                var totalCount = _standListQuery.GetTotalCount();

                return Response<List<StandNumberDto>>.Success(standTypeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<StandNumberDto>>.BadRequestError(
                    $"Error while retrieving stand number options.");
            }
        }

        public async Task<Response<List<SubsystemCodeDto>>> GetSubsystemCodesAsync(SubsystemCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<SubsystemCodeCriteria>(criteria);
                var subsystemTypeOptions = await _subsystemListQuery.GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _subsystemListQuery.GetTotalCount();

                return Response<List<SubsystemCodeDto>>.Success(subsystemTypeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SubsystemCodeDto>>.BadRequestError(
                    $"Error while retrieving subsystem code options.");
            }
        }

        public async Task<Response<List<SystemCodeDto>>> GetSystemCodesAsync()
        {
            try
            {
                var systemTypeOptions = await _systemListQuery.GetQuery(new SystemCodeCriteria()).ToListAsync();
                var totalCount = _systemListQuery.GetTotalCount();

                return Response<List<SystemCodeDto>>.Success(systemTypeOptions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<SystemCodeDto>>.BadRequestError(
                    $"Error while retrieving subsystem code options.");
            }
        }
    }
}
