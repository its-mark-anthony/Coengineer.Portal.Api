using System;
using System.Linq;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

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
                var postFilterProperties = new string[] { "TotalHours", "DurationInHours" };       // TODO: Make this dynamic, ignore post filtering properties
                if (postFilterProperties.Contains(property.Name))
                    continue;

                var value = property.GetValue(entity);
                if (value != null)
                    builder.SetProperty(property.Name, value);
            }

            return new DbRequest(builder.BuildExpressionQuery(), 1, ApiConstants.MaximumPageSize);
        }
    }
}
