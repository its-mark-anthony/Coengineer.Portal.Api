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
    public class DeviceTypeService
        : EntityServiceBase<EngineeringDbContext>, IDeviceTypeService
    {
        private readonly IDeviceTypeListQuery _typeListQuery;
        private readonly IDeviceTypeIoListQuery _typeIoListQuery;
        private readonly IDeviceTypeIoCreateCommand _typeIoCreate;

        public DeviceTypeService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<DeviceTypeService> logger,
            IDeviceTypeListQuery typeListQuery,
            IDeviceTypeIoListQuery typeIoListQuery,
            IDeviceTypeIoCreateCommand typeIoCreate)
            : base(context, context.UserContext, mapper, logger)
        {
            _typeListQuery = typeListQuery;
            _typeIoListQuery = typeIoListQuery;
            _typeIoCreate = typeIoCreate;
        }

        public async Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync(DeviceTypeCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<DeviceTypeCriteria>(criteria);
                var types = await _typeListQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _typeListQuery.GetTotalCount();

                return Response<List<DeviceTypeDto>>.Success(types, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceTypeDto>>.BadRequestError(
                    $"Error while retrieving device types.");
            }
        }

        public async Task<Response<DeviceTypeDto>> GetDeviceTypeAsync(Guid id)
        {
            try
            {
                var type = await _typeListQuery
                    .GetQuery(new DeviceTypeCriteria() { Id = id, GetById = true })
                    .ToListAsync();

                var mappedEntity = type.FirstOrDefault();
                return Response<DeviceTypeDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<DeviceTypeDto>.BadRequestError(
                    $"Error while retrieving device type with id {id}.");
            }
        }

        public async Task<Response<List<DeviceTypeIoDto>>> GetDeviceTypeIosAsync(DeviceTypeIoCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<DeviceTypeIoCriteria>(criteria);
                var typeIos = await _typeIoListQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _typeIoListQuery.GetTotalCount();

                return Response<List<DeviceTypeIoDto>>.Success(typeIos, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeviceTypeIoDto>>.BadRequestError(
                    $"Error while retrieving device type ios.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchDeviceTypeIoAsync(Guid id, DeviceTypeIoPatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<DeviceTypeIo>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching device type io with id: {id}.");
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

                await _typeIoCreate.ExecuteAsync(commandModel);

                var entityResult = _typeIoCreate.GetResult();
                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating device type io.");
            }
        }
    }
}
