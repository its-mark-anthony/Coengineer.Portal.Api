using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetTemplateQuery :
        IDbQuery2<ProjectBudgetTemplate, ProjectBudgetTemplateCriteria>
    { }

    public class ProjectBudgetTemplateQuery :
        DbQueryBase2<ProjectBudgetTemplate, ProjectBudgetTemplateCriteria>,
        IProjectBudgetTemplateQuery
    {
        public ProjectBudgetTemplateQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProjectBudgetTemplate> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProjectBudgetTemplates.AsNoTracking()
                .Include(budget => budget.ParentBudgetTemplate)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    budget => budget.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.Type.HasValue,
                    budget => budget.Type.Equals(_criteria.Type.Value))
                .ConditionalWhere(() => _criteria.CategoryType.HasValue,
                    budget => budget.CategoryType.Equals(_criteria.CategoryType.Value));

            return query;
        }
    }

    public class ProjectBudgetTemplateCriteria : BaseCriteria
    {
        public BudgetType? Type { get; set; }
        public CompanyCategoryType? CategoryType { get; set; }
    }
}
