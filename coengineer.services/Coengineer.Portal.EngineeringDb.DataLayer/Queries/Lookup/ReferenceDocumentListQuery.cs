using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IReferenceDocumentListQuery :
        IDbQuery2<ReferenceDocumentDto, ReferenceDocumentCriteria>
    { }

    public class ReferenceDocumentListQuery :
        DbQueryBase2<ReferenceDocumentDto, ReferenceDocumentCriteria>,
        IReferenceDocumentListQuery
    {
        public ReferenceDocumentListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ReferenceDocumentDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.ReferenceDocuments
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    document => document.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ReferenceDocumentTypeId.HasValue,
                    document => document.ReferenceDocumentTypeId.Equals(_criteria.ReferenceDocumentTypeId.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.DocumentNumber),
                    (_criteria.DocumentNumber, document => document.DocumentNumber))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToReferenceDocumentDto(entity));
        }
    }

    public class ReferenceDocumentCriteria : BaseFilterCriteria
    {
        public Guid? ReferenceDocumentTypeId { get; set; }
        public string DocumentNumber { get; set; }
    }
}
