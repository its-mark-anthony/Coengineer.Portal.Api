using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IAttachmentListQuery :
        IDbQuery2<AttachmentDto, AttachmentListCriteria>
    { }

    public class AttachmentListQuery :
        DbQueryBase2<AttachmentDto, AttachmentListCriteria>,
        IAttachmentListQuery
    {

        public AttachmentListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<AttachmentDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Attachments
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    entity => entity.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    entity => entity.EntityType.Equals(_criteria.EntityType.Value))
                .WherePropertyExists(_criteria.Ids,
                    (entity => entity.Id, targetId => targetId))
                .AsNoTracking();

            return query.Select(entity => new AttachmentDto
            {
                Id = entity.Id,
                FileName = entity.FileName,
                FileUrl = entity.FileUrl,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                SavedFileName = entity.SavedFileName
            });
        }
    }

    public class AttachmentListCriteria : BaseFilterCriteria
    {
        public Guid? EntityId { get; set; }

        public AttachmentEntityType? EntityType { get; set; }
    }
}
