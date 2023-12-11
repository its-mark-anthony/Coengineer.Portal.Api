using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ICurrencyQuery :
        IDbQuery2<CurrencyDto, CurrencyQueryFilter>
    { }

    public class CurrencyQuery :
        DbQueryBase2<CurrencyDto, CurrencyQueryFilter>,
        ICurrencyQuery
    {
        public CurrencyQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {  }

        protected override IQueryable<CurrencyDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Currencies.AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    c => c.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    c => _criteria.Ids.Contains(c.Id))
                // Filter by Company
                .ConditionalWhereContains(() =>
                !string.IsNullOrEmpty(_criteria.Code) ||
                !string.IsNullOrEmpty(_criteria.NumCode) ||
                !string.IsNullOrEmpty(_criteria.Symbol),
                (_criteria.Code, c => c.Code),
                (_criteria.NumCode, c => c.NumCode),
                (_criteria.Symbol, c => c.Symbol));

            return query.Select(entity => CurrencyMapping.MapToCurrencyDto(entity));
        }
    }

    public class CurrencyQueryFilter : BaseFilterCriteria
    {
        public string Code { get; set; }
        public string NumCode { get; set; }
        public string Symbol { get; set; }
    }
}
