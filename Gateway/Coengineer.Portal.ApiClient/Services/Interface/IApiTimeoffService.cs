using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService : IApiClientBase
    {
        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            TimeoffReportCriteria criteria);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(
            TimeoffRangesCriteria criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffRangeDto>> UpdateTimeoffRangeAsync(Guid id, TimeoffRangeUpdateDto payload);

        Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload);
    }
}
