using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    internal class TimeoffRangeApprovalEntity : IApprovalEntity
    {
        private readonly IApiTimeoffService _timeoffService;

        public TimeoffRangeApprovalEntity(IApiTimeoffService timeoffService)
        {
            _timeoffService = timeoffService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new TimeoffRangesCriteriaDto { Ids = new List<Guid>(entityIds) };
            var searchResults = await _timeoffService.SearchTimeoffRangesAsync(entityRequest, ApiRequester.Admin);
            return searchResults?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var timeoff = await _timeoffService.GetTimeoffRangeAsync(entityId, ApiRequester.Admin);

            if (timeoff.Data != null &&
                !timeoff.Data.Timeoffs.IsNullOrEmpty()) return true;

            return false;
        }

        public async Task<Guid> GetEntityReferenceId(Guid entityId)
        {
            var timeoff = await _timeoffService.GetTimeoffRangeAsync(entityId, ApiRequester.Admin);
            return timeoff?.Data?.UserId ?? Guid.Empty;
        }
    }
}
