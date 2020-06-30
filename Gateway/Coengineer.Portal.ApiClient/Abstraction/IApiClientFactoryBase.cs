using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto> : IApiClientBase
    {
        Task<ServiceCollectionResponse<TEntityDto>> GetEntitiesAsync(DbRequest request);
        Task<ServiceEntityResponse<TEntityDetailsDto>> GetEntityAsync(Guid id);
        Task<ServiceEntityResponse<TEntityDetailsDto>> CreateEntityAsync(TCreateDto payload);
        Task<ServiceEntityResponse<TEntityDetailsDto>> UpdateEntityAsync(Guid id, TUpdateDto payload);
        Task<ServiceEntityResponse<TEntityDetailsDto>> DeleteEntityAsync(Guid id);
    }
}
