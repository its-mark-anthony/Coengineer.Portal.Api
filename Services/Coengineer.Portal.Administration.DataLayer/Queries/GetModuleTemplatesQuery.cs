using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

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
            var query = await FilterEntitiesAsync(_context, _request);

            query = query
                .Include(moduleTemplate => moduleTemplate.Module)
                .Include(moduleTemplate => moduleTemplate.ModuleTemplateColumnGroups)
                    .ThenInclude(moduleTemplateColumnGroups => moduleTemplateColumnGroups.ModuleTemplateColumns)
                        .ThenInclude(moduleTemplateColumn => moduleTemplateColumn.Column);

            query = query
                .AsEnumerable()
                .Select(moduleTemplate =>
                {
                    moduleTemplate.ModuleTemplateColumnGroups = moduleTemplate.ModuleTemplateColumnGroups
                        .Select(moduleTemplateColumnGroups => {
                            moduleTemplateColumnGroups.ModuleTemplateColumns = moduleTemplateColumnGroups.ModuleTemplateColumns
                                .AsQueryable()
                                .ToOrderedHashset(moduleTemplateColumn => moduleTemplateColumn.DisplayOrder);

                            return moduleTemplateColumnGroups;
                        })
                        .AsQueryable()
                        .ToOrderedHashset(moduleTemplateColumnGroup => moduleTemplateColumnGroup.DisplayOrder);
                    return moduleTemplate;
                })
                .AsQueryable();

            return query;
        }
    }
}
