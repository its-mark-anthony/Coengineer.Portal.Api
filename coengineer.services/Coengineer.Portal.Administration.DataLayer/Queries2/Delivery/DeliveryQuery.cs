using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IDeliveryQuery :
        IDbQuery2<DeliveryDto, DeliveryQueryCriteria>
    { }

    public class DeliveryQuery(
        AdministrationDbContext dbContext) :
        DbQueryBase2<DeliveryDto, DeliveryQueryCriteria>(dbContext),
        IDeliveryQuery
    {
        protected override IQueryable<DeliveryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Deliveries.AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    d => d.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    d => _criteria.Ids.Contains(d.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name),
                    (_criteria.Name, d => d.ContactUserName));

            return query
                .Select(d => new DeliveryDto
                {
                    Id = d.Id,
                    ContactUserName = d.ContactUserName,
                    ContactPhone = d.ContactPhone,
                    Address = new Address
                    {
                        Street = d.AddressStreet,
                        City = d.AddressCity,
                        State = d.AddressState,
                        PostalCode = d.AddressPostalCode,
                        Country = d.AddressCountry
                    }
                });
        }
    }

    public class DeliveryQueryCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string PhoneNumber { get; set; }
    }
}
