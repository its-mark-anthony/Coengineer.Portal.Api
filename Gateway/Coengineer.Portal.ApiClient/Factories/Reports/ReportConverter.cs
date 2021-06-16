using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ReportConverter
    {
        public static UsersCriteriaDto CreateReportDbRequest(UserReportDto userReport)
        {
            var criteria = new UsersCriteriaDto();

            if (!userReport
                .GetType()
                .GetProperties()
                .Select(property => property.GetValue(userReport))
                .Any(value => !Object.ReferenceEquals(null, value)))
            {
                return null;
            }

            criteria.FirstName = userReport.FirstName;
            criteria.MiddleName = userReport.MiddleName;
            criteria.LastName = userReport.LastName;
            criteria.MobilePhone = userReport.MobilePhone;
            criteria.Emails = userReport.Emails;

            return criteria;
        }

        public static TimesheetsCriteria CreateReportDbRequest(TimesheetReportDto timesheetReport)
        {
            var timesheetCriteria = new TimesheetsCriteria();

            if (!timesheetReport
                .GetType()
                .GetProperties()
                .Select(property => property.GetValue(timesheetReport))
                .Any(value => !Object.ReferenceEquals(null, value)))
            {
                return timesheetCriteria;
            }

            // TODO (Elliot)
            //timesheetCriteria.Statuses = timesheetReport.Statuses;
            timesheetCriteria.UserIds = timesheetReport.UserIds;
            timesheetCriteria.DateFrom = timesheetReport.DateFrom;
            timesheetCriteria.DateTo = timesheetReport.DateTo;
            timesheetCriteria.DateEntry = timesheetReport.DateEntry;
            if (!timesheetReport.UserNames.IsNullOrEmpty())
            {
                var userIds = new List<Guid>();
                if (!timesheetCriteria.UserIds.IsNullOrEmpty())
                    userIds.AddRange(timesheetCriteria.UserIds);

                userIds.AddRange(timesheetReport.UserNames);
                timesheetCriteria.UserIds = userIds.Distinct();
            }

            return timesheetCriteria;
        }

        public static TimeoffsCriteria CreateReportDbRequest(TimeoffReportDto timeoffReport)
        {
            var criteria = new TimeoffsCriteria();

            if (!timeoffReport
                .GetType()
                .GetProperties()
                .Select(property => property.GetValue(timeoffReport))
                .Any(value => !Object.ReferenceEquals(null, value)))
            {
                return criteria;
            }

            criteria.Types = timeoffReport.Types;
            criteria.Ranges = timeoffReport.Ranges;
            criteria.UserIds = timeoffReport.UserNames;
            criteria.Statuses = timeoffReport.Statuses;
            criteria.DateFrom = timeoffReport.DateFrom;
            criteria.DateTo = timeoffReport.DateTo;
            criteria.Comment = timeoffReport.Comment;

            return criteria;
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
