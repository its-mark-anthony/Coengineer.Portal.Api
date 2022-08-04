using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IReferenceDocumentTypeListQuery :
        IDbQuery2<ReferenceDocumentTypeDto, ReferenceDocumentTypeCriteria>
    { }

    public class ReferenceDocumentTypeListQuery :
        DbQueryBase2<ReferenceDocumentTypeDto, ReferenceDocumentTypeCriteria>,
        IReferenceDocumentTypeListQuery
    {
        public ReferenceDocumentTypeListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ReferenceDocumentTypeDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.ReferenceDocumentTypes
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    documentType => documentType.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Type),
                    (_criteria.Type, documentType => documentType.Type))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToReferenceDocumentTypeDto(entity));
        }
    }

    public class ReferenceDocumentTypeCriteria : BaseFilterCriteria
    {
        public string Type { get; set; }
    }
}
