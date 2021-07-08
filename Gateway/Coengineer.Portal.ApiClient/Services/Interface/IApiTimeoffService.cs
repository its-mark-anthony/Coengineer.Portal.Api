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

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(TimeoffsCriteria criteria);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(
            TimeoffRangesCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffRangeDto>> UpdateTimeoffRangeAsync(Guid id, TimeoffUpdateDto payload);

        Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload);
    }
}
