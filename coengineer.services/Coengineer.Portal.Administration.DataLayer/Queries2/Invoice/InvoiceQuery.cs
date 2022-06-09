using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceQuery :
        IDbQuery2<InvoiceDto, BaseCriteria>
    { }

    public class InvoiceQuery :
        DbQueryBase2<InvoiceDto, BaseCriteria>,
        IInvoiceQuery
    {
        private readonly IMapper _mapper;

        public InvoiceQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<InvoiceDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Invoices
                .Include(invoice => invoice.InvoiceLineItems)
                .Include(invoice => invoice.Company)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .OrderBy(entity => entity.CreatedOn)
                .OrderBy(entity => entity.OrderReference);

            return query
                .AsEnumerable()
                .Select(entity => new InvoiceDto
                {
                    Id = entity.Id,
                    OrderReference = entity.OrderReference,
                    InvoiceNo = entity.InvoiceNo,
                    PaymentDate = entity.PaymentDate,
                    InvoiceToId = entity.InvoiceToId,
                    InvoiceTo = entity.Company.Name,
                    Company = _mapper.Map<CompanyDto>(entity.Company),
                    Title = entity.Title,
                    Status = entity.Status,
                    InvoiceDate = entity.InvoiceDate,
                    EntityId = entity.EntityId,
                    EntityType = entity.EntityType,
                    InvoiceLineItems = _mapper.Map<List<InvoiceLineItemDto>>(entity.InvoiceLineItems)
                })
                .AsQueryable();
        }
    }
}
