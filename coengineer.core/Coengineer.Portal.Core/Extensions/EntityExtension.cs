using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class EntityExtension
    {
        public static DataTable ConvertReportToDataTable(this IEnumerable<IReportResponseBaseDto> entities, ReportDetailsDto report)
        {
            var dataTable = new DataTable(report.Name.ToPascalCase());

            var orderColumns = report.ReportRowGroups
                .OrderBy(rowGroup => rowGroup.DisplayOrder)
                .Select(rowGroup => rowGroup.ReportColumn)
                .ToList();
            orderColumns.AddRange(report.ReportColumns
                .Where(reportColumn => !orderColumns.Any(orderColumn => orderColumn.Id == reportColumn.Id))
                .OrderBy(reportColumn => reportColumn.DisplayOrder));

            //dataTable.Columns.AddRange(orderColumns.Select(reportColumn => new DataColumn(reportColumn.Column.Name)).ToArray());

            //foreach (var entity in entities)
            //{
            //    var rowData = new List<object>();
            //    foreach (var column in orderColumns)
            //    {
            //        var property = entity.GetType().GetProperty(column.Column.Field.ToPascalCase());
            //        if (property == null)
            //            property = entity.GetType().GetProperty(column.Column.Name.ToPascalCase());

            //        if (property == null)
            //            rowData.Add(null);
            //        else
            //        {
            //            var value = property.GetValue(entity);
            //            if (value != null && value.GetType() == typeof(Instant))
            //                rowData.Add(((Instant)value).ToString(ApiConstants.DefaultDateFormat, null));
            //            else
            //                rowData.Add(value);
            //        }
            //    }
            //    dataTable.Rows.Add(rowData.ToArray());
            //}

            return dataTable;
        }

        public static ICollection<TEntity> SortTree<TEntity>(
            this ICollection<TEntity> entities,
            string treePropertName,
            SortOrder sortOrder,
            params string[] propertyNames)
                where TEntity : class
        {
            if (entities.IsNullOrEmpty())
                return entities;

            var properties = new List<Expression<Func<TEntity, object>>>();
            foreach (var propertyName in propertyNames)
            {
                var parameter = Expression.Parameter(typeof(TEntity), "entity");
                var parameterExpression = Expression.Property(parameter, propertyName);
                var parameterLambda = Expression.Lambda<Func<TEntity, object>>(parameterExpression, parameter);
                properties.Add(parameterLambda);
            }

            var sortedEntities = entities
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TEntity>(
                        sortOrder,
                        properties.ToArray()));
            foreach (var entity in sortedEntities)
            {
                var childProperty = typeof(TEntity).GetProperty(treePropertName);
                var childEntities = (ICollection<TEntity>)childProperty.GetValue(entity);
                if (!childEntities.IsNullOrEmpty())
                {
                    var sortedChildEntities = childEntities.SortTree(treePropertName, sortOrder, propertyNames);
                    childProperty.SetValue(entity, sortedChildEntities);
                }
            }

            return sortedEntities?.ToList();
        }
    }
}