using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace Coengineer.Portal.Shared
{
    public static class EnumerableExtension
    {
        /// <summary>
        /// Returns true when the enumerable items is null or empty
        /// </summary>
        /// <param name="enumerable">Enumerable item list to be checked</param>
        public static bool IsNullOrEmpty<TEntity>(
            this IEnumerable<TEntity> enumerable, 
            Func<TEntity, bool> predicate = null)
        {
            return Equals(enumerable, null) || !(Equals(predicate, null) ? 
                enumerable.Any() : 
                enumerable.Any(predicate));
        }

        /// <summary>
        /// Returns true when the collection items count is not zero
        /// </summary>
        /// <param name="enumerable">Collection item list to be checked</param>
        public static bool HasRecords<TEntity>(this ICollection<TEntity> collection)
        {
            return collection.Count != 0;
        }

        /// <summary>
        /// Returns true when there are duplicate items
        /// </summary>
        /// <param name="enumerable">Enumerable items list to be checked</param>
        /// <param name="predicate">Predicate if provided will do the group comparison otherwise default</param>
        public static bool HasDuplicate<TEntity>(
            this IEnumerable<TEntity> enumerable,
            Func<TEntity, object> predicate = null)
        {
            if (Equals(enumerable, null)) return false;

            return !Equals(predicate, null) ?
                enumerable.GroupBy(predicate).Any(group => group.Count() > 1) :
                enumerable.Count() != enumerable.Distinct().Count();
        }

        /// <summary>
        /// Converts the enumerable items to data table
        /// Note: This will prioritize the name attribute of field if provided.
        /// </summary>
        /// <param name="enumerable">Enumerable items</param>
        /// <param name="properties">Properties to be populated</param>
        public static DataTable ToDataTable<TEntity>(
            this IEnumerable<TEntity> enumerable, 
            List<PropertyInfo> properties)
        {
            var dataTable = new DataTable();
            var entityInstance = Activator.CreateInstance<TEntity>();

            properties.ForEach(property =>
            {
                var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                var propertyName = AttributeUtility.GetPropertyDisplayName(property);
                // TODO(apascual): need to check if the property type should change
                // to corresponding type? or should we always enforce to make it string?
                dataTable.Columns.Add(propertyName, typeof(string));
            });

            // Create data rows
            enumerable?.ToList().ForEach(item =>
            {
                if (item == null) { return; }

                var dataRow = dataTable.NewRow();
                properties.ForEach(property =>
                {
                    var propertyName = AttributeUtility.GetPropertyDisplayName(property);
                    var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    var propertyValue = CommonUtility.ConvertRecordDisplayString(item, property);
                    if (propertyValue == null) { return; }
                    dataRow[propertyName] = propertyValue;
                });
                dataTable.Rows.Add(dataRow);
            });
            return dataTable;
        } 

        /// <summary>
        /// Converts the enumerable items to data table
        /// Note: This will prioritize the name attribute of field if provided.
        /// </summary>
        /// <param name="enumerable">Enumerable items</param>
        public static DataTable ToDataTable<TEntity>(this IEnumerable<TEntity> enumerable)
        {
            if (enumerable.IsNullOrEmpty()) { return null; }
            var entityProperties = typeof(TEntity).GetProperties().ToList();
            return enumerable.ToDataTable(entityProperties);
        }
    }
}
