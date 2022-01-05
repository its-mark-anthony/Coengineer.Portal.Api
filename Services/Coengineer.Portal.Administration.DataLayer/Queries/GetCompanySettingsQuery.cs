using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompanySettingsQuery : DbQueryBase<CompanySetting, CompanySettingsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetCompanySettingsQuery(
            AdministrationDbContext context,
            Request<CompanySettingsCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<CompanySetting>> PerformQueryAsync()
        {
            var entities = _context.CompanySettings
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.CompanyId.HasValue,
                    entity => entity.CompanyId.Equals(Criteria.CompanyId.Value))
                .ConditionalWhere(() => Criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(Criteria.CoreSettingId.Value));

            return await Task.Run(() => entities);
        }
    }
}
