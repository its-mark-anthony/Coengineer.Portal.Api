using System;
using System.Linq;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

using Microsoft.EntityFrameworkCore;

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
                    p => _criteria.CompanyId.HasValue ?
                    p.CompanyId == _criteria.CompanyId.Value :
                    p.CompanyId == UserContext.CompanyId)
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Name, entity => entity.Name),
                    (_criteria.Description, entity => entity.Description));

            return query
                .OrderBy(c => c.Name)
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

    public class ClientQueryCriteria : BaseFilterCriteria
    {
        public Guid? CompanyId { get; set; }
        public bool ShowAllByTenant { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
