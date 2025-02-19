using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    internal class TimeoffRangeApprovalEntity : IApprovalEntity
    {
        private readonly ITimeoffService _timeoffService;

        public TimeoffRangeApprovalEntity(ITimeoffService timeoffService)
        {
            _timeoffService = timeoffService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds, bool showApprovalHistory = true)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new TimeoffRangesCriteriaDto { Ids = new List<Guid>(entityIds), ShowAllByTenant = true };
            var searchResults = await _timeoffService.SearchTimeoffRangesAsync(entityRequest);
            return searchResults?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var timeoff = await _timeoffService.GetTimeoffRangeAsync(entityId, new EntityRetrievalOptionDto
            {
                ShowAllByTenant = true,
                SkipAttachmentDownload = true
            });

            if (timeoff.Data != null &&
                !timeoff.Data.Timeoffs.IsNullOrEmpty()) return true;

            return false;
        }

        public async Task<Guid> GetEntityReferenceId(Guid entityId)
        {
            var timeoff = await _timeoffService.GetTimeoffRangeAsync(entityId, new EntityRetrievalOptionDto
            {
                ShowAllByTenant = true,
                SkipAttachmentDownload = true
            });
            return timeoff?.Data?.UserId ?? Guid.Empty;
        }

        public async Task<EntityThresholdDto> CheckEntityAutoApproveAsync(Guid entityId)
        {
            return null;
        }
    }
}
