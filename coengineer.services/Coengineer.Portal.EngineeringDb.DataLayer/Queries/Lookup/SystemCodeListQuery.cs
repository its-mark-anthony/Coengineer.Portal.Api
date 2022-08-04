using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ISystemCodeListQuery :
        IDbQuery2<SystemCodeDto, SystemCodeCriteria>
    { }

    public class SystemCodeListQuery :
        DbQueryBase2<SystemCodeDto, SystemCodeCriteria>,
        ISystemCodeListQuery
    {
        public SystemCodeListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SystemCodeDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.SystemCodes
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    system => system.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Code),
                    (_criteria.Code, system => system.Code))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToSystemCodeDto(entity));
        }
    }

    public class SystemCodeCriteria : BaseFilterCriteria
    {
        public string Code { get; set; }
    }
}
