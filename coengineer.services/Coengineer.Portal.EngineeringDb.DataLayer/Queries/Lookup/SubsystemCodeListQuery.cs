using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ISubsystemCodeListQuery :
        IDbQuery2<SubsystemCodeDto, SubsystemCodeCriteria>
    { }

    public class SubsystemCodeListQuery :
        DbQueryBase2<SubsystemCodeDto, SubsystemCodeCriteria>,
        ISubsystemCodeListQuery
    {
        public SubsystemCodeListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SubsystemCodeDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.SubsystemCodes
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    subsystem => subsystem.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.SystemId.HasValue,
                    subsystem => subsystem.SystemId.Equals(_criteria.SystemId.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Code),
                    (_criteria.Code, subsystem => subsystem.Code))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToSubsystemCodeDto(entity));
        }
    }

    public class SubsystemCodeCriteria : BaseFilterCriteria
    {
        public Guid? SystemId { get; set; }
        public string Code { get; set; }
    }
}
