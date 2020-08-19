using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public interface IDbSeed<TEntity>
    {
        void SeedData(ModelBuilder modelBuilder);

        static IEnumerable<TEntity> RecordSet { get; }
    }
}
