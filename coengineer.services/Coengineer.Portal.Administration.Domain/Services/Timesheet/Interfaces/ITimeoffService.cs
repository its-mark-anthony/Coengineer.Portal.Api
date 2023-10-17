using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ITimeoffService : IEntityServiceBase
    {
        Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(TimeoffsCriteriaDto criteria);

        Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(Guid id, EntityRetrievalOptionDto option = null);

        Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(TimeoffRangesCriteriaDto criteria);

        Task<Response<List<TimeoffRangeDto>>> GetTimeoffWeekByDateAsync(
            string dateString,
            Guid? userId = null);

        Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
            Guid id,
            TimeoffRangeSaveDto payload);

        Task<Response<IdResponseDto>> CreateTimeoffRangeAsync(TimeoffRangeSaveDto payload);

        Task<Response<List<TimeoffStatusDto>>> GetTimeoffStatusMonthAsync(TimeoffStatusCriteriaDto criteria);
    }
}
