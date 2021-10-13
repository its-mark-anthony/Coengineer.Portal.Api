using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public static class TreeeUtility
    {
        /// <summary>
        /// Search deeply in a tree structure by defining the definition against the records
        /// </summary>
        /// <param name="entities">Records of the entity to search with</param>
        /// <param name="childExpression">Children items expression</param>
        /// <param name="predicate">Predicate on how to search the record</param>
        public static TEntity DeepItemSearch<TEntity>(
            List<TEntity> entities,
            Expression<Func<TEntity, ICollection<TEntity>>> childExpression,
            Predicate<TEntity> predicate)
        {
            TEntity target = default;
            foreach (var entity in entities)
            {
                var childrenRecords = childExpression.Compile().Invoke(entity)?.ToList();

                if (!childrenRecords.IsNullOrEmpty())
                {
                    var deepResult = DeepItemSearch(childrenRecords, childExpression, predicate);
                    if (deepResult != null)
                    {
                        target = deepResult;
                        break;
                    }
                }

                if (predicate(entity))
                {
                    target = entity;
                    break;
                }
            }
            return target;
        } 
    }
}
