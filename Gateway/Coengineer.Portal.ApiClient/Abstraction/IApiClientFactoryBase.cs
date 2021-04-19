using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria> : IApiClientBase
        where TCriteria : ISearchCriteria
    {
        Task<ServiceCollectionResponse<TEntityDto>> SearchEntitiesAsync(
            TCriteria request,
            Paging paging,
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceEntityResponse<TEntityDetailsDto>> GetEntityAsync(
            Guid id, 
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceEntityResponse<TEntityDetailsDto>> CreateEntityAsync(
            TCreateDto payload, 
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceEntityResponse<TEntityDetailsDto>> UpdateEntityAsync(
            Guid id, 
            TUpdateDto payload, 
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceEntityResponse<TEntityDetailsDto>> DeleteEntityAsync(
            Guid id, 
            ApiRequester requester = ApiRequester.Secured);
    }
}
