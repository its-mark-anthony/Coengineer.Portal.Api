using System;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IVendorContactQuery :
        IDbQuery2<VendorContactDto, VendorContactQueryFilter>
    { }

    public class VendorContactQuery :
        DbQueryBase2<VendorContactDto, VendorContactQueryFilter>,
        IVendorContactQuery
    {
        public VendorContactQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<VendorContactDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.VendorContacts.AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    v => v.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    v => _criteria.Ids.Contains(v.Id))
                .ConditionalWhere(() => _criteria.VendorId.HasValue,
                    v => v.VendorId.Equals(_criteria.VendorId))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Phone) ||
                    !string.IsNullOrWhiteSpace(_criteria.Email),
                    (_criteria.Name, v => v.Name),
                    (_criteria.Phone, v => v.Phone),
                    (_criteria.Email, v => v.Email));

            return query
                .Select(v => new VendorContactDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Phone = v.Phone,
                    Email = v.Email,
                    VendorId = v.VendorId
                });
        }
    }

    public class VendorContactQueryFilter : BaseFilterCriteria
    {
        public Guid? VendorId { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }
}
