using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;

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
                .Include(v => v.Attachments)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    v => v.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    v => _criteria.Ids.Contains(v.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.SupplierReference),
                    (_criteria.Name, v => v.Name),
                    (_criteria.SupplierReference, v => v.SupplierReference));

            return query
                .Select(v => new VendorDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    SupplierReference = v.SupplierReference,
                    Address = new Address
                    {
                        Street = v.AddressStreet,
                        City = v.AddressCity,
                        State = v.AddressState,
                        PostalCode = v.AddressPostalCode,
                        Country = v.AddressCountry
                    }
                });
        }
    }

    public class VendorQueryCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }
    }
}
