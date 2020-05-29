using System;
using System.Linq.Expressions;

namespace Coengineer.Portal.Core
{
    public interface IExpressionOperator<TEntity>
    {
        Expression<Func<TEntity, bool>> BuildExpression();
    }
}
