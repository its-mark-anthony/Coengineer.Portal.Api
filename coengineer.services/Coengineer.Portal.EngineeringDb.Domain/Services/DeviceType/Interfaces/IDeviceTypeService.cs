using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public interface IDeviceTypeService : IEntityServiceBase
    {
        Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync(DeviceTypeCriteriaDto criteria);

        Task<Response<DeviceTypeDto>> GetDeviceTypeAsync(Guid id);

        Task<Response<List<DeviceTypeIoDto>>> GetDeviceTypeIosAsync(DeviceTypeIoCriteriaDto criteria);

        Task<Response<IdResponseDto>> PatchDeviceTypeIoAsync(Guid id, DeviceTypeIoPatchDto payload);

        Task<Response<IdResponseDto>> CreateDeviceTypeIoAsync(Guid id, DeviceTypeIoSaveDto payload);
    }
}
