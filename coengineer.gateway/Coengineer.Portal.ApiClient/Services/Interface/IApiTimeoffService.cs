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
            TimeoffsCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(
            TimeoffRangesCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffRangeDto>>> GetTimeoffWeekByDateAsync(
            string date,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<TimeoffRangeDto>>> GetUserTimeoffWeekByDateAsync(
            string date,
            Guid userId,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeSaveDto payload);

        Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
        	Guid id,
        	TimeoffRangeSaveDto payload);

        Task<Response<List<TimeoffStatusDto>>> GetTimeoffStatusMonthAsync(TimeoffStatusCriteriaDto criteria);
    }
}
