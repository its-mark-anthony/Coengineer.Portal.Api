using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModuleTemplatesQuery : DbQueryCollectionBase<ModuleTemplate>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<ModuleTemplatesCriteria> _request;

        public GetModuleTemplatesQuery(
            AdministrationDbContext context,
            DbRequest<ModuleTemplatesCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<ModuleTemplate>> PerformQueryAsync()
        {
            var query = _context.ModuleTemplates
                .ConditionalInclude(() => _request.Criteria.IncludeModule,
                    moduleTemplate => moduleTemplate.Module)
                .ConditionalInclude(() => _request.Criteria.IncludeColumns,
                    moduleTemplate => moduleTemplate.ModuleTemplateColumnGroups,
                    group => group.ModuleTemplateColumns,
                    template => template.Column)
                .ConditionalInclude(() => _request.Criteria.IncludeFilters,
                    moduleTemplate => moduleTemplate.ModuleTemplateFilterGroups,
                    group => group.ModuleTemplateFilters,
                    template => template.Column);

            if (_request.Criteria.SortTemplates)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<ModuleTemplate, ModuleTemplateColumnGroup>(
                            SortOrder.Ascending,
                            entity => entity.ModuleTemplateColumnGroups,
                            property => property.DisplayOrder));
            }

            if (_request.Criteria.SortColumns)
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

            if (_request.Criteria.SortFilters)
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

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
