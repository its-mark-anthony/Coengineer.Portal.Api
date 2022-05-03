using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ITimeoffService : IEntityServiceBase
    {
        Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(Request<TimeoffsCriteria> request);

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(Request<TimeoffReportCriteria> request);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(Guid id);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(Request<TimeoffRangesCriteria> request);

        Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
            Guid id,
            TimeoffRangeUpdateDto payload);

        Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload);
    }
}
