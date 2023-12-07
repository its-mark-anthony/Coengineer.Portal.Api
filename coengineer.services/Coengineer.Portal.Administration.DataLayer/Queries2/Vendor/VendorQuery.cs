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
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    v => v.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    v => _criteria.Ids.Contains(v.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name),
                    (_criteria.Name, v => v.Name));

            return query
                .Select(v => new VendorDto
                {
                    Id = v.Id,
                    Name = v.Name,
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
