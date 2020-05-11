using System;
using System.Diagnostics;
using System.Linq;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbMigration : IDbMigration
    {
        private readonly AdministrationDbContext _context;

        public AdministrationDbMigration(AdministrationDbContext context)
        {
            _context = context;
        }

        public void StartDbMigration()
        {
            try
            {
                if (_context.Database.GetPendingMigrations().Any())
                {
                    _context.Database.Migrate();
                    Debug.WriteLine($"{_context.GetType().Name} Successfully migrated the database.");
                }
                else
                {
                    Debug.WriteLine($"{_context.GetType().Name} Database is up to date.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
}
