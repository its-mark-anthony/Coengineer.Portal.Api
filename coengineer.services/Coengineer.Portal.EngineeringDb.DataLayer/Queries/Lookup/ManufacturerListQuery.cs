using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IManufacturerListQuery :
        IDbQuery2<ManufacturerDto, ManufacturerCriteria>
    { }

    public class ManufacturerListQuery :
        DbQueryBase2<ManufacturerDto, ManufacturerCriteria>,
        IManufacturerListQuery
    {
        public ManufacturerListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ManufacturerDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.Manufacturers
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    manufacturer => manufacturer.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Name),
                    (_criteria.Name, manufacturer => manufacturer.Name))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Description, manufacturer => manufacturer.Description))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToManufacturerDto(entity));
        }
    }

    public class ManufacturerCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }
    }
}
