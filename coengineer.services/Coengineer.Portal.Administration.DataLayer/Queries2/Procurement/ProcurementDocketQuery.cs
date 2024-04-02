using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementDocketQuery :
        IDbQuery2<ProcurementDocketDto, ProcurementDocketCriteria>
    { }

    public class ProcurementDocketQuery :
        DbQueryBase2<ProcurementDocketDto, ProcurementDocketCriteria>,
        IProcurementDocketQuery
    {

        public ProcurementDocketQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementDocketDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProcurementDockets
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    entity => entity.ProcurementId.Equals(_criteria.ProcurementId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (entity => entity.Id, targetId => targetId))
                .AsNoTracking();

            return query.Select(entity => new ProcurementDocketDto
            {
                Id = entity.Id,
                FileName = entity.FileName,
                FileUrl = entity.FileUrl,
                ProcurementId = entity.ProcurementId,
                SavedFileName = entity.SavedFileName
            });
        }
    }

    public class ProcurementDocketCriteria : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
