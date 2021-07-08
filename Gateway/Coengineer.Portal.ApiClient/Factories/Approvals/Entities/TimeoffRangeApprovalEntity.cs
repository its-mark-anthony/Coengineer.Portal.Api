using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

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
            var entityRequest = new TimeoffRangesCriteriaDto();
            entityRequest.Ids = entityIds;

            var searchResults = await _timeoffService.SearchTimeoffRangesAsync(entityRequest, ApiRequester.Admin);
            return searchResults?.Data as IEnumerable<TEntity>;
        }
    }
}
