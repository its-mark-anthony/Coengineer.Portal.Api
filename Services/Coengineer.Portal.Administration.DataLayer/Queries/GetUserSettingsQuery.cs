using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserSettingsQuery : DbQueryBase<UsertSetting, UserSettingsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserSettingsQuery(
            AdministrationDbContext context,
            Request<UserSettingsCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<UsertSetting>> PerformQueryAsync()
        {
            var entities = _context.UserSettings
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(Criteria.UserId.Value))
                .ConditionalWhere(() => Criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(Criteria.CoreSettingId.Value));

            return await Task.Run(() => entities);
        }
    }
}
