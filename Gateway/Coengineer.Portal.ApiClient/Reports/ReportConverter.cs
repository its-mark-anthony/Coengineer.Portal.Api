using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ReportConverter
    {
        public static DbRequest<UsersCriteria> CreateReportDbRequest(UserReportDto userReport)
        {
            if (!userReport.GetType().GetProperties().Select(property => property.GetValue(userReport)).Any(value => !Object.ReferenceEquals(null, value)))
                return new DbRequest<UsersCriteria>();

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.FirstName), nameof(UserDto.FirstName), userReport.FirstName)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.MiddleName), nameof(UserDto.MiddleName), userReport.MiddleName)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.LastName), nameof(UserDto.LastName), userReport.LastName)
                .SetProperty(() => !string.IsNullOrWhiteSpace(userReport.MobilePhone), nameof(UserDto.MobilePhone), userReport.MobilePhone);

            if (!userReport.Emails.IsNullOrEmpty())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var email in userReport.Emails)
                    builder = builder.SetProperty(nameof(UserDto.Email), email);
            }

            return new DbRequest<UsersCriteria>(builder.BuildExpressionQuery());
        }

        public static DbRequest<TimesheetsCriteria> CreateReportDbRequest(TimesheetReportDto timesheetReport)
        {
            if (!timesheetReport.GetType().GetProperties().Select(property => property.GetValue(timesheetReport)).Any(value => !Object.ReferenceEquals(null, value)))
                return new DbRequest<TimesheetsCriteria>();

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator);

            if (!timesheetReport.Statuses.IsNullOrEmpty()) {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var status in timesheetReport.Statuses)
                    builder = builder.SetProperty(nameof(TimesheetDto.Status), status);
            }

            if (!timesheetReport.UserIds.IsNullOrEmpty())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var userId in timesheetReport.UserIds)
                    builder = builder.SetProperty(nameof(TimesheetDto.UserId), userId);
            }

            if (!timesheetReport.UserNames.IsNullOrEmpty())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var userId in timesheetReport.UserNames)
                    builder.SetProperty(nameof(TimesheetDto.UserId), userId);
            }

            if (timesheetReport.DateFrom.HasValue && timesheetReport.DateTo.HasValue)
            {
                builder.AddSubOperator(ExpressionConstants.DateRangeOperator)
                    .SetProperty(nameof(TimesheetDto.DateFrom), timesheetReport.DateFrom)
                    .SetProperty(nameof(TimesheetDto.DateTo), timesheetReport.DateTo);
            }

            return new DbRequest<TimesheetsCriteria>(builder.BuildExpressionQuery());
        }

        public static DbRequest<TimeoffsCriteria> CreateReportDbRequest(TimeoffReportDto timeoffReport)
        {
            if (!timeoffReport.GetType().GetProperties().Select(property => property.GetValue(timeoffReport)).Any(value => !Object.ReferenceEquals(null, value)))
                return new DbRequest<TimeoffsCriteria>();

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.AndOperator);

            if (!timeoffReport.Types.IsNullOrEmpty())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var type in timeoffReport.Types)
                    builder = builder.SetProperty(nameof(TimeoffDto.Type), type);
            }

            if (!timeoffReport.Ranges.IsNullOrEmpty()) {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var range in timeoffReport.Ranges)
                    builder = builder.SetProperty(nameof(TimeoffDto.Range), range);
            }

            if (!timeoffReport.UserNames.IsNullOrEmpty())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach(var userId in timeoffReport.UserNames)
                    builder.SetProperty(nameof(TimesheetDto.UserId), userId);
            }

            if (!timeoffReport.Statuses.IsNullOrEmpty())
            {
                builder.AddSubOperator(ExpressionConstants.OrOperator);
                foreach (var status in timeoffReport.Statuses)
                    builder = builder.SetProperty(nameof(TimeoffDto.Status), status);
            }

            if (timeoffReport.DateFrom.HasValue && timeoffReport.DateTo.HasValue) 
            {
                builder.AddSubOperator(ExpressionConstants.DateRangeOperator)
                    .SetProperty(nameof(TimeoffDto.DateFrom), timeoffReport.DateFrom)
                    .SetProperty(nameof(TimeoffDto.DateTo), timeoffReport.DateTo);
            }

            if (!string.IsNullOrWhiteSpace(timeoffReport.Comment)) {
                builder.AddSubOperator(ExpressionConstants.ContainsOperator);
                builder.SetProperty(nameof(TimeoffDto.Comment), timeoffReport.Comment);
            }

            return new DbRequest<TimeoffsCriteria>(builder.BuildExpressionQuery());
        }

        public static UserReportDto ConvertToUserReport<TEntity>(TEntity reportDto)
        {
            var userReport = new UserReportDto();

            foreach (var entityProperty in reportDto.GetType().GetProperties())
            {
                var userProperty = typeof(UserReportDto).GetProperty(entityProperty.Name);
                if (userProperty == null)
                {
                    userProperty = typeof(UserReportDto).GetProperty(entityProperty.Name.ToPlural());
                    if (userProperty == null) { continue; }
                }

                var entityPropertyValue = entityProperty.GetValue(reportDto);
                if (entityPropertyValue != null)
                    userProperty.SetValue(userReport, entityPropertyValue);
            }

            return userReport;
        }
    }
}
