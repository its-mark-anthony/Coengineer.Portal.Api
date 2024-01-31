using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementVendorInvoiceQuery :
        IDbQuery2<ProcurementVendorInvoiceDto, ProcurementVendorInvoiceCriteria>
    { }

    public class ProcurementVendorInvoiceQuery :
        DbQueryBase2<ProcurementVendorInvoiceDto, ProcurementVendorInvoiceCriteria>,
        IProcurementVendorInvoiceQuery
    {

        public ProcurementVendorInvoiceQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementVendorInvoiceDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProcurementVendorInvoices
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    entity => entity.ProcurementId.Equals(_criteria.ProcurementId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (entity => entity.Id, targetId => targetId))
                .AsNoTracking();

            return query.Select(entity => new ProcurementVendorInvoiceDto
            {
                Id = entity.Id,
                FileName = entity.FileName,
                FileUrl = entity.FileUrl,
                ProcurementId = entity.ProcurementId,
                SavedFileName = entity.SavedFileName
            });
        }
    }

    public class ProcurementVendorInvoiceCriteria : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
