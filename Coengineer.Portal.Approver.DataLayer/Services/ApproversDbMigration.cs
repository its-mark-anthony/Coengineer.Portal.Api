using System;
using System.Diagnostics;
using System.Linq;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class ApproversDbMigration : IDbMigration
    {
        private readonly ApproversDbContext _context;

        public ApproversDbMigration(ApproversDbContext context)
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
