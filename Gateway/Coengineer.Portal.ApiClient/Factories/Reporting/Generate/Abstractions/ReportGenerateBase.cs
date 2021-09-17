using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ReportGenerateBase<TRequest, TResponse>
        where TRequest : new ()
    {
        protected Paging ReportPaging { get; private set; }
        protected TRequest ReportRequest { get; private set; }
        protected ReportDetailsDto ReportDetails { get; private set; }
        protected IServiceProvider ServiceProvider { get; private set; }

        public ReportGenerateBase(
            IServiceProvider serviceProvider,
            ReportDetailsDto reportDetails,
            ReportGenerateRequestDto reportRequest)
        {
            ServiceProvider = serviceProvider;
            ReportDetails = reportDetails;
            ReportRequest = CommonUtility.ConvertDynamicToObject<TRequest>(reportRequest.FilterRequest);
            ReportPaging = reportRequest.Paging;
        }

        protected List<TResponse> GenerateGroupRecords(List<TResponse> flatRecords)
        {
            if (flatRecords.IsNullOrEmpty()) { return null; }

            // Get row group column names
            var rowGroupColumns = ReportDetails.ReportRowGroups.Select(rowGroup => rowGroup.ReportColumn);
            var rowGroupColumnNames = rowGroupColumns.Select(column => column.FieldName)?.ToList();
            if (rowGroupColumnNames.IsNullOrEmpty())
            {
                return flatRecords;
            }

            // Group flat records based on column names
            var groupedItems = flatRecords
                .GroupBy(item => string.Join(GlobalConstants.SeparatorComma,
                    rowGroupColumnNames
                        .Select(columnName => item.GetType().GetProperty(columnName).GetValue(item, null)?.ToString())
                        .Where(value => !string.IsNullOrEmpty(value))
                        .ToArray())
                ).ToList();

            // Normalize group items by making the priorityrowgroup as main key
            var finalReports = new List<TResponse>();
            var finalReportsMap = new Dictionary<string, List<IGrouping<string, TResponse>>>();
            var priorityRowGroup = rowGroupColumnNames.First();

            groupedItems.ForEach(groupItem =>
            {
                var splittedKey = groupItem.Key.Split(GlobalConstants.SeparatorComma)
                    .Select(item => item.Trim())?.ToList();
                if (splittedKey?.Count() <= 0) { return; }

                var priorityGroupKey = splittedKey.First();
                if (finalReportsMap.TryGetValue(priorityGroupKey, out var subReportGroup))
                {
                    subReportGroup.Add(groupItem);
                    return;
                }

                var newGroupList = new List<IGrouping<string, TResponse>>
                {
                    groupItem
                };
                finalReportsMap.TryAdd(priorityGroupKey, newGroupList);
            });

            // Get the first priority group
            var groupOperatorColumns = ReportDetails.ReportColumns.Where(reportColumn =>
                reportColumn.DataOperator.HasValue && reportColumn.DataOperator != DataOperator.None);

            foreach (var itemMap in finalReportsMap)
            {
                var recordType = typeof(TResponse);

                // Add the main group to the list of records
                var mainGroupEntry = Activator.CreateInstance<TResponse>();
                var mainGroupProperty = recordType.GetProperty(priorityRowGroup);
                var mainGroupValue = CommonUtility.ConvertDataByType<object>(
                    mainGroupProperty.PropertyType, itemMap.Key);
                mainGroupProperty.SetValue(mainGroupEntry, itemMap.Key);

                if (!groupOperatorColumns.IsNullOrEmpty())
                {
                    var allRecords = itemMap.Value
                        .SelectMany(subGroup => subGroup.ToList())
                        .ToList();
                    groupOperatorColumns.ToList().ForEach(operatorColumn =>
                    {
                        var targetProperty = recordType.GetProperty(operatorColumn.FieldName);
                        var calculatedValue = ExecuteDataOperator(
                            allRecords,
                            record => (decimal)targetProperty.GetValue(record, null),
                            operatorColumn.DataOperator.Value);
                        targetProperty?.SetValue(mainGroupEntry, calculatedValue);
                    });
                }
                finalReports.Add(mainGroupEntry);

                // Iterate in each values
                itemMap.Value.ForEach(itemGroup =>
                {
                    var splittedKey = itemGroup.Key.Split(GlobalConstants.SeparatorComma)
                        .Select(item => item.Trim())?.ToList();
                    if (splittedKey?.Count() != rowGroupColumnNames.Count()) { return; }

                    // Create entries for sub-group columns
                    for (int columnIdx = 0; columnIdx < rowGroupColumnNames.Count(); columnIdx++)
                    {
                        if (columnIdx == 0) { continue; }

                        var subGroupEntry = Activator.CreateInstance<TResponse>();
                        var subGroupProperty = recordType.GetProperty(rowGroupColumnNames[columnIdx]);
                        var subGroupValue = CommonUtility.ConvertDataByType<object>(
                            subGroupProperty.PropertyType, splittedKey[columnIdx]);
                        subGroupProperty.SetValue(subGroupEntry, subGroupValue);

                        if (!groupOperatorColumns.IsNullOrEmpty())
                        {
                            var subGroupRecords = itemGroup.ToList();
                            groupOperatorColumns.ToList().ForEach(operatorColumn =>
                            {
                                var targetProperty = recordType.GetProperty(operatorColumn.FieldName);
                                var calculatedValue = ExecuteDataOperator(
                                    subGroupRecords,
                                    record => (decimal)targetProperty.GetValue(record, null),
                                    operatorColumn.DataOperator.Value);
                                targetProperty?.SetValue(subGroupEntry, calculatedValue);
                            });
                        }
                        finalReports.Add(subGroupEntry);
                    }

                    // Create entries for each data
                    itemGroup.ToList().ForEach(flatRecord =>
                    {
                        rowGroupColumnNames.ForEach(columnName =>
                        {
                            recordType.GetProperty(columnName)?.SetValue(flatRecord, null);
                        });
                        finalReports.Add(flatRecord);
                    });
                });
            }
            return finalReports;
        }

        /// <summary>
        /// Executes the Data Operator on the Summary Option for Grouping
        /// </summary>
        protected decimal ExecuteDataOperator(
            List<TResponse> records, 
            Expression<Func<TResponse, decimal>> recordFunc,
            DataOperator dataOperator)
        {
            if (records.IsNullOrEmpty()) { return 0; }

            var calculatedValue = 0.0M;
            switch (dataOperator)
            {
                case DataOperator.Sum:
                    calculatedValue = records
                        .Select(record => recordFunc.Compile().Invoke(record))
                        .Sum();
                    break;
                case DataOperator.Average:
                    calculatedValue = records
                        .Select(record => recordFunc.Compile().Invoke(record))
                        .Average();
                    break;
                // You can add more operators here if you wish to
            }
            return calculatedValue;
        }
    }
}
