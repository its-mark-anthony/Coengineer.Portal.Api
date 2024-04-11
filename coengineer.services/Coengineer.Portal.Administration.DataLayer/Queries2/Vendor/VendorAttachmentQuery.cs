using System;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorAttachmentQuery :
        IDbQuery2<AttachmentDto, VendorAttachmentFilter>
    { }

    public class VendorAttachmentQuery :
        DbQueryBase2<AttachmentDto, VendorAttachmentFilter>,
        IVendorAttachmentQuery
    {

        public VendorAttachmentQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<AttachmentDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.VendorAttachments
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.VendorId.HasValue,
                    entity => entity.VendorId.Equals(_criteria.VendorId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (entity => entity.Id, targetId => targetId))
                .AsNoTracking();

            return query.Select(entity => new AttachmentDto
            {
                Id = entity.Id,
                FileName = entity.FileName,
                FileUrl = entity.FileUrl,
                SavedFileName = entity.SavedFileName,
                EntityId = entity.VendorId,
                EntityType = Shared.AttachmentEntityType.Vendor,
            });
        }
    }

    public class VendorAttachmentFilter : BaseFilterCriteria
    {
        public Guid? VendorId { get; set; }
    }
}
