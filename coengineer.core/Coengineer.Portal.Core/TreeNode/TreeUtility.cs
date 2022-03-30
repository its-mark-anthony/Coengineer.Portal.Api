using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public static class TreeUtility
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

        /// <summary>
        /// Find all ascendants of a tree data for a certain property/record outputted as a list
        /// </summary>
        /// <param name="resultList">Result of the Property</param>
        /// <param name="propertyExpression">Property expression on how the items be get</param>
        /// <param name="entities">Records of the entity to search with</param>
        /// <param name="childExpression">Children items expression</param>
        /// <param name="predicate">Predicate on how to search the record</param>
        /// <returns></returns>
        public static IList<TResult> FindAllAscendants<TEntity, TResult>(
            IList<TResult> resultList,
            Expression<Func<TEntity, TResult>> propertyExpression,
            IList<TEntity> entities,
            Expression<Func<TEntity, ICollection<TEntity>>> childExpression,
            Predicate<TEntity> predicate)
        {
            if (entities.IsNullOrEmpty()) return null;

            foreach (var entity in entities)
            {
                var childrenRecords = childExpression.Compile().Invoke(entity)?.ToList();

                var deepResult = FindAllAscendants(resultList, propertyExpression, childrenRecords, childExpression, predicate);
                if (!deepResult.IsNullOrEmpty() || predicate(entity))
                {
                    resultList.Add(propertyExpression.Compile().Invoke(entity));
                    break;
                }
            }

            return resultList.Reverse().ToList();
        }

        /// <summary>
        /// Input a List of Data and re-create the data by organized level data
        /// </summary>
        /// <typeparam name="TEntity">Tasks|</typeparam>
        /// <param name="entities">Entity Records to be re-created</param>
        /// <param name="childExpression">Child Expression</param>
        /// <param name="parentIdExpression">Parent Id Expression</param>
        /// <param name="itemsForGroupExpression">Items used for Group Expression</param>
        /// <returns>Returns the Collection with organized level data</returns>
        public static ICollection<TEntity> ConvertDataByLevel<TEntity>(
            ICollection<TEntity> entities,
            Expression<Func<TEntity, ICollection<TEntity>>> childExpression,
            Expression<Func<TEntity, Guid?>> parentIdExpression,
            params Expression<Func<TEntity, object>>[] itemsForGroupExpression
        ) where TEntity : class
        {
            if (entities.IsNullOrEmpty())
                return entities;

            List<TEntity> targetTree = new();

            // Child Property collection and Parent Id Property
            var childProperty = GetPropertyFromExpression<TEntity>(childExpression.Body as MemberExpression);
            var parentIdProperty = GetPropertyFromExpression<TEntity>(parentIdExpression.Body as MemberExpression);

            // Property list for grouping
            var itemProperties = new List<PropertyInfo> { };
            itemProperties.AddRange(itemsForGroupExpression.Select(
                item => GetPropertyFromExpression(item)));

            // Last on Group key is the Parent Id property
            itemProperties.Add(parentIdProperty);

            // Group the List based on the Properties
            var groupExpression = ExpressionUtility.GroupByExpression<TEntity>(
                itemProperties.Select(prop => prop.Name).ToArray());
            var groupRecords = entities
                .GroupBy(groupExpression.Compile())
                .OrderBy(task => task.Key);

            // Set the Tree Level Data
            foreach (var group in groupRecords)
            {
                var records = group.Select(record => record);

                // 1st Level (Main)
                if (group.Key.Equals(groupRecords.First().Key))
                {
                    targetTree.AddRange(records);
                }
                else
                {
                    // Supply sub levels based from main
                    // Parent Id is required which is from the last group key
                    var parentIdValue = group.Key.GetType().GetProperties().LastOrDefault().GetValue(group.Key);
                    SetChildDataLevel(targetTree, parentIdValue, records, childProperty);
                }
            }
            return targetTree;
        }

        /// <summary>
        /// Set Child Data Level
        /// </summary>
        /// <typeparam name="TEntity">Tasks|</typeparam>
        /// <param name="treeEntity">Tree Entity</param>
        /// <param name="parentIdValue">Parent Id Value</param>
        /// <param name="childRecords">Child Records</param>
        /// <param name="childProperty">Child Property</param>
        private static void SetChildDataLevel<TEntity>(List<TEntity> treeEntity,
            object parentIdValue, IEnumerable<TEntity> childRecords, PropertyInfo childProperty)
        {
            if (treeEntity.IsNullOrEmpty()) return;

            foreach (var record in treeEntity)
            {
                var idProperty = record.GetType().GetProperty(nameof(EntityBaseDto.Id));
                if (Equals(idProperty.GetValue(record), parentIdValue))
                {
                    childProperty.SetValue(record, childRecords.ToList());
                    break;
                }
                else
                {
                    var childPropertyValue = (List<TEntity>)childProperty.GetValue(record);
                    SetChildDataLevel(childPropertyValue, parentIdValue, childRecords, childProperty);
                }
            }
        }

        private static PropertyInfo GetPropertyFromExpression<TEntity>(MemberExpression bodyExpression)
        {
            return typeof(TEntity).GetProperty(bodyExpression.Member?.Name);
        }

        private static PropertyInfo GetPropertyFromExpression<TEntity>(
            Expression<Func<TEntity, object>> expression)
        {
            if (expression.Body is MemberExpression memberExpression)
            {
                return (PropertyInfo)memberExpression.Member;
            }
            else
            {
                var op = ((UnaryExpression)expression.Body).Operand;
                return (PropertyInfo)((MemberExpression)op).Member;
            }
        }
    }
}
