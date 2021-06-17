using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService : IApiClientBase
    {
        Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(TimeoffsCriteria criteria, ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffDto>> GetTimeoffAsync(Guid id, ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(TimeoffsCriteria criteria);

        Task<Response<TimeoffRangeDto>> CreateTimeoffAsync(TimeoffCreateDto payload);

        Task<Response<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto payload);
    }
}
