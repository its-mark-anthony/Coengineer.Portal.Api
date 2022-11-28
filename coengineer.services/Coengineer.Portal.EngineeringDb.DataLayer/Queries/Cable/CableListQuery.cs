using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ICableListQuery :
        IDbQuery2<CableDto, CableCriteria>
    { }

    public class CableListQuery :
        DbQueryBase2<CableDto, CableCriteria>,
        ICableListQuery
    {
        private EngineeringDbContext _context;
        public CableListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<CableDto> BuildQuery()
        {
            // once dynamic querying was fixed
            _context = DbContext as EngineeringDbContext;
            var query = _context.Cables
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    cable => cable.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    device => device.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableId),
                        _criteria.CableId, cable => cable.CableId))
                .ConditionalWhere(() => 0 < _criteria.CableNo,
                    device => device.CableNo.Equals(_criteria.CableNo))
                .AsNoTracking();

            return query.Select(entity => CableMapping.MapToCableDto(entity));
        }
    }

    public class CableCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public int CableNo { get; set; }

        public string CableId { get; set; }
    }
}
