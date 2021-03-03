using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModuleTemplatesQuery : DbQueryBase<ModuleTemplate, ModuleTemplatesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetModuleTemplatesQuery(
            AdministrationDbContext context,
            DbRequest<ModuleTemplatesCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ModuleTemplate>> PerformQueryAsync()
        {
            var query = _context.ModuleTemplates
                .ConditionalInclude(() => Criteria.IncludeModule,
                    moduleTemplate => moduleTemplate.Module)
                .ConditionalInclude(() => Criteria.IncludeColumns,
                    moduleTemplate => moduleTemplate.ModuleTemplateColumnGroups,
                    group => group.ModuleTemplateColumns,
                    template => template.Column)
                .ConditionalInclude(() => Criteria.IncludeFilters,
                    moduleTemplate => moduleTemplate.ModuleTemplateFilterGroups,
                    group => group.ModuleTemplateFilters,
                    template => template.Column);

            if (Criteria.SortTemplates)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<ModuleTemplate, ModuleTemplateColumnGroup>(
                            SortOrder.Ascending,
                            entity => entity.ModuleTemplateColumnGroups,
                            property => property.DisplayOrder));
            }

            if (Criteria.SortColumns)
            {
                query = query
                    .AsEnumerable()
                    .Select(module =>
                    {
                        module.ModuleTemplateColumnGroups = module.ModuleTemplateColumnGroups
                            .AsQueryable()
                            .IncludeOrderByCollection(
                                new OrderByCollection<ModuleTemplateColumnGroup, ModuleTemplateColumn>(
                                    SortOrder.Ascending,
                                    entity => entity.ModuleTemplateColumns,
                                    property => property.DisplayOrder))
                            .ToHashSet();
                        return module;
                    })
                    .AsQueryable();
            }

            if (Criteria.SortFilters)
            {
                query = query
                    .AsEnumerable()
                    .Select(module =>
                    {
                        module.ModuleTemplateFilterGroups = module.ModuleTemplateFilterGroups
                            .AsQueryable()
                            .IncludeOrderByCollection(
                                new OrderByCollection<ModuleTemplateFilterGroup, ModuleTemplateFilter>(
                                        SortOrder.Ascending,
                                        entity => entity.ModuleTemplateFilters,
                                        property => property.DisplayOrder))
                            .ToHashSet();
                        return module;
                    })
                    .AsQueryable();
            }

            return await Task.Run(() => query);
        }
    }
}
