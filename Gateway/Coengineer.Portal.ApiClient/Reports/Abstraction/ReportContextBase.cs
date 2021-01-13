using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ReportContextBase
    {
        public abstract Task<GenerateReportResponseDto> GenerateAsync(
            dynamic payload,
            ReportDetailsDto report,
            Paging paging);

        public abstract Task<DataTable> GenerateTableAsync(
            dynamic payload,
            ReportDetailsDto report);

        protected TEntity ConvertToEntity<TEntity>(dynamic dynamicData)
            where TEntity : new()
        {
            if (Object.ReferenceEquals(null, dynamicData)) return new TEntity();

            var options = SerializerUtility.GetJsonSerializerOptions();
            string dynamicJson = JsonSerializer.Serialize(dynamicData, options);

            return dynamicJson.DeserializeEntity<TEntity>();
        }

        protected List<TReportResponse> GroupReport<TReportResponse>(
            IEnumerable<KeyValuePair<string, DataOperator>> fields,
            IEnumerable<TReportResponse> reportData)
                where TReportResponse : class, new()
        {
            var groupReportData = new List<TReportResponse>();
            var field = fields.FirstOrDefault();
            if (field.Equals(default))
                return reportData.ToList();

            if (field.Value == DataOperator.Group)
            {
                fields = fields.Where(perField => !perField.Equals(field));
                var groupbyExpression = ExpressionUtility
                    .BuildGroupByExpression<TReportResponse>(field.Key);
                var grouppedReportData = reportData
                    .AsQueryable()
                    .GroupBy(groupbyExpression);
                var aggregateOperators = CommonUtility
                    .GetGroupRequiredOperators();

                foreach (var grouppedReport in grouppedReportData)
                {
                    var data = new TReportResponse();
                    var aggregatorFields = fields
                        .Where(perField => aggregateOperators
                            .Contains(perField.Value));
                    var reportBuilder = new ReportBuilder<TReportResponse>(grouppedReport);

                    data = reportBuilder.BuildReportEntity(aggregatorFields);
                    data = SetValue(field.Key, grouppedReport.Key, data);
                    groupReportData.Add(data);
                    var subGroup = GroupReport(fields, grouppedReport);
                    if (!subGroup.IsNullOrEmpty()) { groupReportData.AddRange(subGroup); }
                }
            }
            else
            {
                var remainingFields = fields.Where(perField => !perField.Equals(DataOperator.Group));
                foreach (var reportDatum in reportData)
                {
                    var reportBuilder = new ReportBuilder<TReportResponse>(reportDatum);
                    var data = reportBuilder.BuildReportEntity(remainingFields);
                    groupReportData.Add(data);
                }
            }

            return groupReportData;
        }

        private TEntityClass SetValue<TEntityClass>(
            string propertyName,
            object propertyValue,
            TEntityClass classObject)
                where TEntityClass : class, new()
        {
            if (classObject == null)
                classObject = new TEntityClass();

            var property = typeof(TEntityClass).GetProperty(propertyName.ToPascalCase());
            if (property == null)
                return classObject;

            property.SetValue(classObject, propertyValue);

            return classObject;
        }
    }
}
