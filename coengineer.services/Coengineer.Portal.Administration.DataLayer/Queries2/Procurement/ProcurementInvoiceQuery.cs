using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementInvoiceQuery :
        IDbQuery2<ProcurementInvoiceDto, ProcurementInvoiceCriteria>
    { }

    public class ProcurementInvoiceQuery :
        DbQueryBase2<ProcurementInvoiceDto, ProcurementInvoiceCriteria>,
        IProcurementInvoiceQuery
    {

        public ProcurementInvoiceQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementInvoiceDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProcurementInvoices
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    entity => entity.ProcurementId.Equals(_criteria.ProcurementId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (entity => entity.Id, targetId => targetId))
                .AsNoTracking();

            return query.Select(entity => new ProcurementInvoiceDto
            {
                Id = entity.Id,
                FileName = entity.FileName,
                FileUrl = entity.FileUrl,
                ProcurementId = entity.ProcurementId,
                SavedFileName = entity.SavedFileName
            });
        }
    }

    public class ProcurementInvoiceCriteria : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
