using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        private readonly DbContext _context;

        public DbCommandBase(DbContext context)
        {
            _context = context;
        }

        public async virtual Task<DbResult<TEntity>> ExecuteAsync()
        {
            try
            {
                if (!ValidatePayload())
                    return DbResult<TEntity>.Error(string.Empty, CommandStatus.ValidationFailed);

                var entity = PerformCommand();
                var saveStatus = await _context.SaveChangesAsync();
                return saveStatus == 0 ?
                    DbResult<TEntity>.Success(entity) :
                    DbResult<TEntity>.Error("Error occured when saving to database.");
            }
            catch (DatabaseAccessException exception)
            {
                return DbResult<TEntity>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return DbResult<TEntity>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract bool ValidatePayload();
        protected abstract TEntity PerformCommand();
    }
}
