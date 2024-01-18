using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementItemQuery :
        IDbQuery2<ProcurementLineItemDto, ProcurementItemListCriteria>
    { }

    public class ProcurementItemQuery :
        DbQueryBase2<ProcurementLineItemDto, ProcurementItemListCriteria>,
        IProcurementItemQuery
    {
        public ProcurementItemQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementLineItemDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.ProcurementLineItems
                .Include(lineItem => lineItem.Procurement)
                    .ThenInclude(lineItem => lineItem.ApprovalHistories)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    lineItem => lineItem.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    lineItem => lineItem.ProcurementId.Equals(_criteria.ProcurementId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .AsNoTracking();

            var projectBudgets = context.ProjectBudgets
                .AsNoTracking()
                .Where(budget => query.Any(lineItem => lineItem.ItemId == budget.Id))
                .Select(budget => new ProjectBudgetDto
                {
                    Id = budget.Id,
                    Code = budget.Code,
                    Name = budget.Name,
                }).ToList();

            return query
                .OrderBy(entity => entity.CreatedOn)
                .Select(entity => ProcurementMapping.MapToProcurementLineItemDto(projectBudgets, entity));
        }
    }

    public class ProcurementItemListCriteria : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
