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
        public static DataTable ConvertReportToDataTable(this IEnumerable<IReportResponseBaseDto> entities, ReportDetailsDto report)
        {
            var dataTable = new DataTable(report.Name.ToPascalCase());

            var orderColumns = report.ReportRowGroups
                .OrderBy(rowGroup => rowGroup.DisplayOrder)
                .Select(rowGroup => rowGroup.ReportColumn)
                .ToList();
            orderColumns.AddRange(report.ReportColumnGroups
                .Select(reportColumnGroup => reportColumnGroup.ReportColumns)
                .SelectMany(reportColumns => reportColumns)
                .Where(reportColumn => !orderColumns.Any(orderColumn => orderColumn.Id == reportColumn.Id))
                .OrderBy(reportColumn => reportColumn.DisplayOrder));

            dataTable.Columns.AddRange(orderColumns.Select(reportColumn => new DataColumn(reportColumn.Column.Name)).ToArray());

            foreach (var entity in entities)
            {
                var rowData = new List<object>();
                foreach (var column in orderColumns)
                {
                    var property = entity.GetType().GetProperty(column.Column.Field.ToPascalCase());
                    if (property == null)
                        property = entity.GetType().GetProperty(column.Column.Name.ToPascalCase());

                    if (property == null)
                        rowData.Add(null);
                    else
                    {
                        var value = property.GetValue(entity);
                        if (value != null && value.GetType() == typeof(Instant))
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