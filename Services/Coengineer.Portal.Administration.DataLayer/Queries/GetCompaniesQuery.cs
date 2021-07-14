using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompaniesQuery : DbQueryBase<Company, CompaniesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetCompaniesQuery(
            AdministrationDbContext context,
            Request<CompaniesCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Company>> PerformQueryAsync()
        {
            var query = _context.Companies
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    company => company.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    company => Criteria.Ids.Contains(company.Id))
                
                .AsNoTracking();

            return await Task.Run(() => query);
        }
    }
}
