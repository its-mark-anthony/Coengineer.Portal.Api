using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ReportConverter
    {
        public static DbRequest CreateReportDbRequest(UserReportDto userReport)
        {
            if (!userReport.GetType().GetProperties().Select(property => property.GetValue(userReport)).Any(value => !Object.ReferenceEquals(null, value)))
                return new DbRequest();

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.FirstName), nameof(UserDto.FirstName), userReport.FirstName)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.LastName), nameof(UserDto.LastName), userReport.LastName)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.Email), nameof(UserDto.Email), userReport.Email)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.MobilePhone), nameof(UserDto), userReport.MobilePhone);

            return new DbRequest(builder.BuildExpressionQuery());
        }

        public static DbRequest CreateReportDbRequest(TimesheetReportDto timesheetReport)
        {
            if (!timesheetReport.GetType().GetProperties().Select(property => property.GetValue(timesheetReport)).Any(value => !Object.ReferenceEquals(null, value)))
                return new DbRequest();

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator)
                .SetProperty(() => timesheetReport.UserId.HasValue, nameof(TimesheetDto.UserId), timesheetReport.UserId)
                .SetProperty(() => timesheetReport.Status.HasValue, nameof(TimesheetDto.Status), timesheetReport.Status);

            if (timesheetReport.UserIds != null && timesheetReport.UserIds.Any())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var userId in timesheetReport.UserIds)
                    builder = builder.SetProperty(nameof(TimesheetDto.UserId), userId);
            }

            if (timesheetReport.UserName != null && timesheetReport.UserName.Any())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var userId in timesheetReport.UserName)
                    builder.SetProperty(nameof(TimesheetDto.UserId), userId);
            }

            if (timesheetReport.DateFrom.HasValue && timesheetReport.DateTo.HasValue)
            {
                builder.AddSubOperator(ExpressionConstants.DateRangeOperator)
                    .SetProperty(nameof(TimesheetDto.DateFrom), timesheetReport.DateFrom)
                    .SetProperty(nameof(TimesheetDto.DateTo), timesheetReport.DateTo);
            }

            return new DbRequest(builder.BuildExpressionQuery());
        }

        public static DbRequest CreateReportDbRequest(TimeoffReportDto timeoffReport)
        {
            if (!timeoffReport.GetType().GetProperties().Select(property => property.GetValue(timeoffReport)).Any(value => !Object.ReferenceEquals(null, value)))
                return new DbRequest();

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator)
                .SetProperty(() => timeoffReport.Type.HasValue, nameof(TimeoffDto.Type), timeoffReport.Type)
                .SetProperty(() => timeoffReport.Range.HasValue, nameof(TimeoffDto.Range), timeoffReport.Range);

            if (timeoffReport.UserIds != null && timeoffReport.UserIds.Any())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var userId in timeoffReport.UserIds)
                    builder = builder.SetProperty(nameof(TimeoffDto.UserId), userId);
            }

            if (timeoffReport.UserName != null && timeoffReport.UserName.Any())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach(var userId in timeoffReport.UserName)
                    builder.SetProperty(nameof(TimesheetDto.UserId), userId);
            }

            if (timeoffReport.DateFrom.HasValue && timeoffReport.DateTo.HasValue) 
            {
                builder.AddSubOperator(ExpressionConstants.DateRangeOperator)
                    .SetProperty(nameof(TimeoffDto.DateFrom), timeoffReport.DateFrom)
                    .SetProperty(nameof(TimeoffDto.DateTo), timeoffReport.DateTo);
            }

            return new DbRequest(builder.BuildExpressionQuery());
        }

        public static UserReportDto ConvertToUserReport<TEntity>(TEntity reportDto)
        {
            var userReport = new UserReportDto();

            foreach (var entityProperty in reportDto.GetType().GetProperties())
            {
                var userProperty = typeof(UserReportDto).GetProperty(entityProperty.Name);
                if (userProperty == null) continue;

                var entityPropertyValue = entityProperty.GetValue(reportDto);
                if (entityPropertyValue != null)
                    userProperty.SetValue(userReport, entityPropertyValue);
            }

            return userReport;
        }
    }
}
