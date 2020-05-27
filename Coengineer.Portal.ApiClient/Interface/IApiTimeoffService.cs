using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService
    {
        Task<ServiceCollectionResponse<TimeoffDto>> GetTimeoffsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> CreateTimeoffAsync(TimeoffCreateDto dto);

        Task<ServiceEntityResponse<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto dto);

        Task<ServiceEntityResponse<TimeoffDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id);
    }
}
