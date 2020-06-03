using System;
using System.Linq.Expressions;

namespace Coengineer.Portal.Core
{
    public static class ExpressionExtensions
    {
        public static Expression<Func<TEntity, bool>> OrElse<TEntity>(
            this Expression<Func<TEntity, bool>> expression, 
            Expression<Func<TEntity, bool>> expressionOr)
        {
            if (expression == null) return expressionOr;

            return Expression.Lambda<Func<TEntity, bool>>(
                Expression.OrElse(new ExpressionSwapper(expression.Parameters[0], expressionOr.Parameters[0]).Visit(expression.Body), expressionOr.Body), 
                expressionOr.Parameters);
        }

        public static Expression<Func<TEntity, bool>> AndAlso<TEntity>(
            this Expression<Func<TEntity, bool>> expression, 
            Expression<Func<TEntity, bool>> expressionAnd)
        {
            if (expression == null) return expressionAnd;

            return Expression.Lambda<Func<TEntity, bool>>(
                Expression.AndAlso(new ExpressionSwapper(expression.Parameters[0], expressionAnd.Parameters[0]).Visit(expression.Body), expressionAnd.Body),
                expressionAnd.Parameters);
        }
    }
}
