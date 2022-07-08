using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiElectricalLookupService : IApiClientBase
    {

        Task<Response<List<DeviceDto>>> GetAssetsAsync();
    }
}
