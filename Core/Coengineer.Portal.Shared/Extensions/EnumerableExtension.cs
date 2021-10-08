using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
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

                dataTable.Columns.Add(propertyName, propertyType);
            });

            // Create data rows
            enumerable.ToList().ForEach(item =>
            {
                if (item == null) { return; }

                var dataRow = dataTable.NewRow();
                properties.ForEach(property =>
                {
                    var propertyName = AttributeUtility.GetPropertyDisplayName(property);
                    var propertyValue = property.GetValue(item);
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
