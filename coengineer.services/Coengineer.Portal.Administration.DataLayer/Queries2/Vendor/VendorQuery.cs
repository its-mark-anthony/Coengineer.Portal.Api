using System.Linq;

using Microsoft.EntityFrameworkCore;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorQuery :
        IDbQuery2<VendorDto, VendorQueryCriteria>
    { }

    public class VendorQuery :
        DbQueryBase2<VendorDto, VendorQueryCriteria>,
        IVendorQuery
    {
        public VendorQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<VendorDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Vendors.AsNoTracking()
                .Include(v => v.Currency)
                .Include(v => v.Contacts)
                .Include(v => v.Attachments)
                .ConditionalInclude(() => _criteria.IncludeDetails,
                    v => v.ProcurementVendors,
                    pv => pv.Procurement)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    v => v.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    v => _criteria.Ids.Contains(v.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name),
                    (_criteria.Name, v => v.Name))
                .ConditionalWhere(() => _criteria.IsActive.HasValue,
                    v => v.IsActive == _criteria.IsActive);

            return query
                .OrderBy(v => v.Name)
                .Select(v => new VendorDto
                {
                    Id = v.Id,
                    CompanyId = v.CompanyId,
                    Name = v.Name,
                    Abn = v.Abn,
                    TradingAs = v.TradingAs,
                    Type = v.Type,
                    PaymentTerm = v.PaymentTerm,
                    Phone = v.Phone,
                    Email = v.Email,
                    Comment = v.Comment,
                    IsActive = v.IsActive,
                    CurrencyId = v.CurrencyId,
                    Currency = CurrencyMapping.MapToCurrencyDto(v.Currency),
                    Address = new Address
                    {
                        Street = v.AddressStreet,
                        City = v.AddressCity,
                        State = v.AddressState,
                        PostalCode = v.AddressPostalCode,
                        Country = v.AddressCountry
                    },
                    Contacts = v.Contacts.Select(c => new VendorContactDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Phone = c.Phone,
                        Email = c.Email,
                    }),
                    Attachments = v.Attachments.Select(a => new AttachmentDto
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        FileUrl = a.FileUrl,
                        SavedFileName = a.SavedFileName,
                        EntityId = a.VendorId,
                        EntityType = AttachmentEntityType.Vendor,
                    }),
                    Procurements = v.ProcurementVendors.Where(pv => pv.Procurement != null)
                    .Select(pv => new ProcurementDto
                    {
                        Id = pv.Procurement.Id,
                        OrderNo = pv.Procurement.OrderNo,
                    }),
                });
        }
    }

    public class VendorQueryCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public bool IncludeDetails { get; set; }

        public bool? IsActive { get; set; }
    }
}
