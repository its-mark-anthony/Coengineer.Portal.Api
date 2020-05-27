using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timeoff.Service
{
    public interface ITimeoffService : IEntityService
    {
        Task<ServiceCollectionResponse<TimeoffDto>> GetTimeoffsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> CreateTimeoffAsync(TimeoffCreateDto createEntity);

        Task<ServiceEntityResponse<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto updateEntity);
        
        Task<ServiceEntityResponse<TimeoffDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id);
    }
}
