using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    [Obsolete("Use the ApiClientBase instead. For Reference: Check IApiApprovalPathService")]
    public interface IApiClientFactoryBase<TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria> : IApiClientBase
        where TCriteria : ISearchCriteria
    {
        Task<Response<List<TEntityDto>>> SearchEntitiesAsync(
            TCriteria request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TEntityDetailsDto>> GetEntityAsync(
            Guid id, 
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TEntityDetailsDto>> CreateEntityAsync(
            TCreateDto payload, 
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TEntityDetailsDto>> UpdateEntityAsync(
            Guid id, 
            TUpdateDto payload, 
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TEntityDetailsDto>> DeleteEntityAsync(
            Guid id, 
            ApiRequester requester = ApiRequester.Secured);
    }
}
