using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiDeviceTypeService : IApiClientBase
    {
        Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync(DeviceTypeCriteriaDto criteria);

        Task<Response<DeviceTypeDto>> GetDeviceTypeAsync(Guid id);

        Task<Response<List<DeviceTypeIoDto>>> GetDeviceTypeIosAsync(Guid id, DeviceTypeIoCriteriaDto criteria);

        Task<Response<IdResponseDto>> PatchDeviceTypeIoAsync(Guid id, DeviceTypeIoPatchDto payload);

        Task<Response<IdResponseDto>> CreateDeviceTypeIoAsync(Guid id, DeviceTypeIoSaveDto payload);

    }
}
