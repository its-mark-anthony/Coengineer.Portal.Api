using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class EntityExtension
    {
        public static DbRequest CreateReportDbRequest(this IReportBaseDto entity)
        {
            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator);

            foreach (var property in entity.GetType().GetProperties())
            {
                var postFilterProperties = new string[] { "totalHours", "durationInHours" };       // TODO: Make this dynamic, ignore post filtering properties
                if (postFilterProperties.Contains(property.Name))
                    continue;

                var value = property.GetValue(entity);
                if (value != null)
                    builder.SetProperty(property.Name, value);
            }

            return new DbRequest(builder.BuildExpressionQuery(), 1, ApiConstants.MaximumPageSize);
        }

        public static DataTable ConvertReportToDataTable(this IEnumerable<IReportBaseDto> entities, ReportDetailsDto report)
        {
            var dataTable = new DataTable(report.Name.ToPascalCase());
            var orderedColumns = report.ReportColumns.OrderBy(reportColumn => reportColumn.DisplayOrder);
            var columnFields = orderedColumns.Select(reportColumn => reportColumn.Column.Field.ToPascalCase());

            dataTable.Columns.AddRange(orderedColumns.Select(reportColumn => new DataColumn(reportColumn.Column.Name)).ToArray());

            foreach (var entity in entities)
            {
                var rowData = new List<object>();
                foreach (var column in columnFields)
                {
                    var property = entity.GetType().GetProperty(column);
                    if (property == null)
                        rowData.Add(null);
                    else
                    {
                        var value = property.GetValue(entity);
                        if (value.GetType() == typeof(Instant))
                            rowData.Add(((Instant)value).ToString(ApiConstants.DefaultDateFormat, null));
                        else
                            rowData.Add(value);
                    }
                }
                dataTable.Rows.Add(rowData.ToArray());
            }

            return dataTable;
        }
    }
}
