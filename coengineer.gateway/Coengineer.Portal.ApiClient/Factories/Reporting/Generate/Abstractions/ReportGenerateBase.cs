using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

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

            foreach (var itemMap in finalReportsMap)
            {
                var recordType = typeof(TResponse);

                // Add the main group to the list of records
                {
                    var mainGroupEntry = CreateEntityEntry(
                         itemMap.Key,
                         priorityRowGroup,
                         ReportDetails.ReportColumns.ToList(),
                         itemMap.Value,
                         true);

                    finalReports.Add(mainGroupEntry);
                }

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

                        var subGroupEntry = CreateEntityEntry(
                            splittedKey[columnIdx],
                            rowGroupColumnNames[columnIdx],
                            ReportDetails.ReportColumns.ToList(),
                            new List<IGrouping<string, TResponse>>() { itemGroup });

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

        protected DataTable GenerateDataTable<TResponseEntity>(IEnumerable<TResponseEntity> responseEntities)
        {
            var displayedProperties = new List<PropertyInfo>();
            var sortedColumnNames = new List<string>();

            // Get Sorted Names
            var rowGroupNames = ReportDetails.ReportRowGroups
                .OrderBy(rowGroup => rowGroup.DisplayOrder)
                .Select(rowGroup => rowGroup.ReportColumn.FieldName)
                .ToList();
            sortedColumnNames.AddRange(rowGroupNames);

            var columnNames = ReportDetails.ReportColumns
                .Where(column => !rowGroupNames.Any(rowGroupName => rowGroupName == column.FieldName))
                .OrderBy(column => column.DisplayOrder)
                .Select(column => column.FieldName)
                .ToList();
            sortedColumnNames.AddRange(columnNames);

            // Convert names to associated property info
            var entityProperties = typeof(TResponseEntity).GetProperties().ToList();
            sortedColumnNames.ForEach(columnName =>
            {
                var columnPropertyFound = entityProperties
                    .Find(entityProperty => entityProperty.Name == columnName);
                if (columnPropertyFound == null) { return; }
                displayedProperties.Add(columnPropertyFound);
            });

            var dataTable = responseEntities.ToDataTable(displayedProperties);
            dataTable.TableName = ReportDetails.Name;
            return dataTable;
        }

        protected int CompareProperties(PropertyInfo first, PropertyInfo second)
        {
            var firstSortOrder = ReportDetails.ReportColumns
                .FirstOrDefault(item => item.FieldName == first.Name)
                ?.DisplayOrder ?? 0;

            var secondSortOrder = ReportDetails.ReportColumns
                .FirstOrDefault(item => item.FieldName == second.Name)
                ?.DisplayOrder ?? 0;

            return firstSortOrder.CompareTo(secondSortOrder);
        }

        protected decimal ExecuteDataGroupOperator(
            List<IGrouping<string, TResponse>> groupRecords,
            PropertyInfo propertyInfo,
            DataOperator dataOperator)
        {
            var flatRecords = groupRecords
                .SelectMany(subGroup => subGroup.ToList())
                .ToList();
            if (flatRecords.IsNullOrEmpty()) { return 0; }

            var calculatedValue = 0.0M;
            Expression<Func<TResponse, decimal>> recordFunc = record => (decimal)propertyInfo.GetValue(record);

            switch (dataOperator)
            {
                case DataOperator.Sum:
                    calculatedValue = flatRecords
                        .Select(record => recordFunc.Compile().Invoke(record))
                        .Sum();
                    break;

                case DataOperator.Average:
                    calculatedValue = flatRecords
                        .Select(record => recordFunc.Compile().Invoke(record))
                        .Average();
                    break;

                case DataOperator.Percentage:
                    var groupKeyAttribute = propertyInfo
                        .GetAttribute<PropertyGroupKeyAttribute>(true);

                    var percentageSum = flatRecords
                        .Select(record => recordFunc.Compile().Invoke(record))
                        .Sum();
                    if (groupKeyAttribute != null)
                    {
                        var customGroupCount = flatRecords
                            .GroupBy(item => item.GetType()
                                ?.GetProperty(groupKeyAttribute.PropertyName)
                                ?.GetValue(item))
                            .Count();
                        calculatedValue = Math.Max(0, percentageSum / customGroupCount);
                    }
                    else
                    {
                        calculatedValue = Math.Max(0, percentageSum / groupRecords.Count);
                    }
                    break;
            }
            return calculatedValue;
        }

        private TResponse CreateEntityEntry(
            object entityCurrentRawValue,
            string propertyName,
            List<ReportColumnDto> reportColumns,
            List<IGrouping<string, TResponse>> groupRecords,
            bool isHeaderRow = false)
        {
            var recordType = typeof(TResponse);
            var entity = Activator.CreateInstance<TResponse>();
            var entityProperty = recordType.GetProperty(propertyName);

            var operatorColumns = reportColumns
                .Where(reportColumn => reportColumn.DataOperator.HasValue &&
                    reportColumn.DataOperator != DataOperator.None)
                .ToList();

            var operatorColumnFound = operatorColumns
                ?.Find(operatorColumn => operatorColumn.FieldName == propertyName);

            if (operatorColumnFound != null)
            {
                var associatedOperator = isHeaderRow ?
                    operatorColumnFound.DataOperator.Value :
                    DataOperator.Sum;

                var calculatedValue = ExecuteDataGroupOperator(
                    groupRecords,
                    entityProperty,
                    associatedOperator);
                entityProperty?.SetValue(entity, calculatedValue);
            }
            else
            {
                var entityValue = CommonUtility.ConvertDataByType<object>(
                    entityProperty.PropertyType,
                    entityCurrentRawValue);

                entityProperty.SetValue(entity, entityValue);
            }

            // This will populate all group headers
            if (isHeaderRow)
            {
                var nextOperatorColumns = operatorColumns
                    .Where(operatorColumn => operatorColumn.FieldName != propertyName)
                    .ToList();

                nextOperatorColumns.ForEach(nextOperatorColumn =>
                {
                    var nextEntityProperty = recordType.GetProperty(nextOperatorColumn.FieldName);
                    if (nextEntityProperty == null) return;

                    var associatedOperator = isHeaderRow ?
                        nextOperatorColumn.DataOperator.Value :
                        DataOperator.Sum;

                    var calculatedValue = ExecuteDataGroupOperator(
                       groupRecords,
                       nextEntityProperty,
                       associatedOperator);
                    nextEntityProperty?.SetValue(entity, calculatedValue);
                });
            }

            // TODO(apascual): This will print all the items
            //var subGroupEntry = Activator.CreateInstance<TResponse>();
            //var subGroupProperty = recordType.GetProperty(rowGroupColumnNames[columnIdx]);
            //var subGroupValue = CommonUtility.ConvertDataByType<object>(
            //    subGroupProperty.PropertyType, splittedKey[columnIdx]);
            //subGroupProperty.SetValue(subGroupEntry, subGroupValue);

            //if (!groupOperatorColumns.IsNullOrEmpty())
            //{
            //    var subGroupRecords = itemGroup.ToList();
            //    groupOperatorColumns.ToList().ForEach(operatorColumn =>
            //    {
            //        var targetProperty = recordType.GetProperty(operatorColumn.FieldName);
            //        if (targetProperty == null) { return; }

            //        var calculatedValue = ExecuteDataOperator(
            //            subGroupRecords,
            //            record => (decimal)targetProperty.GetValue(record, null),
            //            operatorColumn.DataOperator.Value);
            //        targetProperty?.SetValue(subGroupEntry, calculatedValue);
            //    });
            //}

            return entity;
        }
    }
}
