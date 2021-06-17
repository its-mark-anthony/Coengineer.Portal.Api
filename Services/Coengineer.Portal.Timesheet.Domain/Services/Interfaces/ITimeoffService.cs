using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimeoffService : IEntityServiceBase
    {
        Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(Request<TimeoffsCriteria> request);

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(Request<TimeoffsCriteria> request);

        Task<Response<TimeoffDto>> GetTimeOffAsync(Guid id);

        Task<Response<TimeoffRangeDto>> CreateTimeoffAsync(TimeoffCreateDetailsDto createEntity);

        Task<Response<TimeoffDto>> UpdateTimeOffAsync(Guid id, TimeoffUpdateDto updateEntity);
    }
}
