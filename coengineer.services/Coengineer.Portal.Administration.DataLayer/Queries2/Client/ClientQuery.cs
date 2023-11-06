using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IClientQuery :
        IDbQuery2<ClientDto, ClientQueryCriteria>
    { }

    public class ClientQuery :
        DbQueryBase2<ClientDto, ClientQueryCriteria>,
        IClientQuery
    {

        public ClientQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ClientDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Clients.AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    c => c.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    c => _criteria.Ids.Contains(c.Id))
                // Filter by Tenants
                .Where(c => c.TenantId == UserContext.TenantId)
                // Filter by Company
                .ConditionalWhere(() => !_criteria.ShowAllByTenant,
                    p => p.CompanyId == UserContext.CompanyId);

            return query
                .Select(entity => new ClientDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Description = entity.Description,
                    Address = new Address
                    {
                        Street = entity.AddressStreet,
                        City = entity.AddressCity,
                        State = entity.AddressState,
                        PostalCode = entity.AddressPostalCode,
                        Country = entity.AddressCountry
                    }
                });
        }
    }

    public class ClientQueryCriteria : BaseCriteria
    {
        public bool ShowAllByTenant { get; set; }
        public string Name { get; set; }
    }
}
