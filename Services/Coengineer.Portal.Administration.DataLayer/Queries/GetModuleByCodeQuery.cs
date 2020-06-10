using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModuleByCodeQuery : DbQueryBase<Module>
    {
        private readonly int _code;
        private readonly AdministrationDbContext _context;

        public GetModuleByCodeQuery(AdministrationDbContext context, int code)
        {
            _code = code;
            _context = context;
        }

        protected override async Task<Module> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Modules
                    .FirstOrDefaultAsync(module => module.Code == _code)
            );
        }
    }
}
