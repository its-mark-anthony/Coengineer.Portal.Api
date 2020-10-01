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
        public static DataTable ConvertReportToDataTable(this IEnumerable<IReportBaseDto> entities, ReportDetailsDto report)
        {
            var dataTable = new DataTable(report.Name.ToPascalCase());
            var orderedColumns = report.ReportColumnGroups
                .Select(reportColumnGroup => reportColumnGroup.ReportColumns)
                .SelectMany(reportColumns => reportColumns)
                .OrderBy(reportColumn => reportColumn.DisplayOrder);
            dataTable.Columns.AddRange(orderedColumns.Select(reportColumn => new DataColumn(reportColumn.Column.Name)).ToArray());

            foreach (var entity in entities)
            {
                var rowData = new List<object>();
                foreach (var column in orderedColumns)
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

        public static void MapUserDetails(this TimesheetReportDto destination, UserDto source)
        {
            destination.UserId = source.Id;
            destination.EmployeeId = source.EmployeeId;
            destination.FirstName = source.FirstName;
            destination.MiddleName = source.MiddleName;
            destination.LastName = source.LastName;
            destination.Email = source.Email;
            destination.MobilePhone = source.MobilePhone;
            destination.EmploymentStatus = source.Status;
        }

        public static void MapUserDetails(this TimeoffReportDto destination, UserDto source)
        {
            destination.UserId = source.Id;
            destination.EmployeeId = source.EmployeeId;
            destination.FirstName = source.FirstName;
            destination.MiddleName = source.MiddleName;
            destination.LastName = source.LastName;
            destination.Email = source.Email;
            destination.MobilePhone = source.MobilePhone;
            destination.EmploymentStatus = source.Status;
        }
    }
}