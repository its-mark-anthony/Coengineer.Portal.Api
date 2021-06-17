using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Coengineer.Portal.Core
{
    public class DbEntityComparer<TEntity> : IEqualityComparer<TEntity>
        where TEntity : DbEntityBase, new()
    {
        public bool Equals(TEntity x, TEntity y)
        {
            return x.Id.Equals(y.Id);
        }

        public int GetHashCode([DisallowNull] TEntity obj)
        {
            return obj.GetHashCode();
        }
    }
}
