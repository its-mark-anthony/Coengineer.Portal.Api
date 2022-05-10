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
        Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(TimeoffsCriteriaDto criteria);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(Guid id);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(TimeoffRangesCriteriaDto criteria);

        Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
            Guid id,
            TimeoffRangeUpdateDto payload);

        Task<Response<IdResponseDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload);
    }
}
