using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService : IApiClientBase
    {
        Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(
            TimeoffsCriteria criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(
            TimeoffRangesCriteria criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload);

        Task<Response<TimeoffRangeDto>> UpdateTimeoffRangeAsync(Guid id, TimeoffRangeUpdateDto payload);
    }
}
