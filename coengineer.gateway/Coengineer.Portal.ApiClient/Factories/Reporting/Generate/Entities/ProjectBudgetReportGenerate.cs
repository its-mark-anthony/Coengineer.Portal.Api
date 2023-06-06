using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Azure;

namespace Coengineer.Portal.ApiClient
{
    public class ProjectBudgetReportGenerate : ReportGenerateBase<ReportProjectBudgetRequestDto, ReportProjectBudgetMaterialResponseDto>, IReportGenerate
    {
        private readonly IApiProjectBudgetService _apiProjectBudgetService;
        private readonly Dictionary<BudgetType, ReportGenerateModel> _projectBudgetReportModels;

        public ProjectBudgetReportGenerate(
            IServiceProvider serviceProvider,
            ReportDetailsDto reportDetails,
            ReportGenerateRequestDto reportRequest)
            : base(serviceProvider, reportDetails, reportRequest)
        {
            _projectBudgetReportModels = new Dictionary<BudgetType, ReportGenerateModel>();

            _apiProjectBudgetService = serviceProvider.GetService(typeof(IApiProjectBudgetService)) as IApiProjectBudgetService;
        }

        public async Task BuildHeaderAsync()
        {

        }

        public async Task BuildContentAsync()
        {
            // Adjust template based on model
            ReportDetails.Name = GlobalConstants.ReportNameProjectBudget;
            ReportDetails.ReportRowGroups ??= new List<ReportRowGroupDto>();
            ReportDetails.ReportFilters ??= new List<ReportFilterDto>();
            ReportDetails.ReportColumns ??= new List<ReportColumnDto>();

            // Get ProjectBudget data
            var projectBudgets = await _apiProjectBudgetService.GetProjectBudgetsAsync(
                ReportRequest.ProjectId,
                new ProjectBudgetCriteriaDto());

            if (ReportRequest.BudgetType == BudgetType.Labor)
            {
                // Build Labor Content
                var reportModel = new ReportGenerateModel();
                var budgetLaborReportRecords = GenerateBudgetLaborReportResponse(
                    projectBudgets.Data.Where(budget => budget.Type == BudgetType.Labor).ToList());

                reportModel.UpdateDataRecords(budgetLaborReportRecords, budgetLaborReportRecords.Count);
                _projectBudgetReportModels.Add(BudgetType.Labor, reportModel);

                GenerateReportColumns(typeof(ReportProjectBudgetLaborResponseDto));
            }
            else
            {
                // Build Material Content
                var reportModel = new ReportGenerateModel();
                var budgetMaterialReportRecords = GenerateBudgetMaterialReportResponse(
                    projectBudgets.Data.Where(budget => budget.Type == BudgetType.Material).ToList());
                reportModel.UpdateDataRecords(budgetMaterialReportRecords, budgetMaterialReportRecords.Count);
                _projectBudgetReportModels.Add(BudgetType.Material, reportModel);

                GenerateReportColumns(typeof(ReportProjectBudgetMaterialResponseDto));
            }
        }

        public async Task BuildFooterAsync()
        {
        }

        public ReportDetailsDto GetReportDetails()
        {
            return ReportDetails;
        }

        public ReportGenerateModel GetReportGenerateModel()
        {
            var reportGenerateModel = new ReportGenerateModel();
            var combineModels = _projectBudgetReportModels.Select(model => model.Value.DataRecords);

            reportGenerateModel.UpdateDataRecords(combineModels, combineModels.Count());
            return reportGenerateModel;
        }

        public DataTable GetReportDataTable()
        {
            DataTable dataTable = new DataTable();
            _projectBudgetReportModels.TryGetValue(ReportRequest.BudgetType, out var generateModel);

            if (ReportRequest.BudgetType == BudgetType.Labor)
                dataTable = GenerateDataTable(generateModel.DataRecords as IEnumerable<ReportProjectBudgetLaborResponseDto>);
            else if (ReportRequest.BudgetType == BudgetType.Material)
                dataTable = GenerateDataTable(generateModel.DataRecords as IEnumerable<ReportProjectBudgetMaterialResponseDto>);

            dataTable.TableName = Enum.GetName(typeof(BudgetType), ReportRequest.BudgetType);
            return dataTable;
        }

        public IEnumerable<DataTable> GetReportDataTables()
        {
            return _projectBudgetReportModels.Select(model =>
            {
                DataTable dataTable = new DataTable();
                if (model.Value.DataRecords is ReportProjectBudgetLaborResponseDto)
                    dataTable = GenerateDataTable(model.Value.DataRecords as IEnumerable<ReportProjectBudgetLaborResponseDto>);
                else if (model.Value.DataRecords is ReportProjectBudgetMaterialResponseDto)
                    dataTable = GenerateDataTable(model.Value.DataRecords as IEnumerable<ReportProjectBudgetMaterialResponseDto>);

                dataTable.TableName = Enum.GetName(typeof(BudgetType), model.Key);
                return dataTable;
            });
        }

        public async Task<string> GetReportGenerateHtml()
        {
            return string.Empty;
        }

        private void GenerateReportColumns(Type modelType)
        {
            var reportColumns = ReportDetails.ReportColumns.ToList();
            var modelColumns = modelType
                .GetProperties()
                .Select(entity => new ReportColumnDto() { FieldName = entity.Name });
            reportColumns.AddRange(modelColumns);

            ReportDetails.ReportColumns = reportColumns
                .DistinctBy(column => column.FieldName)
                .ToList();
        }

        private List<ReportProjectBudgetLaborResponseDto> GenerateBudgetLaborReportResponse(List<ProjectBudgetDto> projectBudget)
        {
            var projectBudgetReports = new List<ReportProjectBudgetLaborResponseDto>();
            if (projectBudget.IsNullOrEmpty()) { return projectBudgetReports; }

            foreach (var budget in projectBudget)
            {
                projectBudgetReports.Add(new ReportProjectBudgetLaborResponseDto()
                {
                    ProjectName = budget.Name,
                    CostCode = budget.Code,
                    BudgetHours = budget.TotalValue.ToString(ApiConstants.DefaultStringDecimalFormat),
                    BudgetCost = budget.IsParent 
                        ? budget.TotalCost.ToCurrencyString()
                        : budget.Cost.ToCurrencyString(),
                    BudgetSell = budget.IsParent 
                        ? budget.TotalSell.ToCurrencyString()
                        : budget.Sell.ToCurrencyString(),
                    ActualHours = budget.IsParent 
                        ? budget.TotalActual.ToString(ApiConstants.DefaultStringDecimalFormat) 
                        : budget.ActualValue.ToString(ApiConstants.DefaultStringDecimalFormat),
                    ForecastHours = budget.TotalForeCast.ToString(ApiConstants.DefaultStringDecimalFormat),
                    ActualCost = budget.TotalCostToDate.ToCurrencyString(),
                    ActualSell = budget.TotalSellToDate.ToCurrencyString(),
                    HoursToComplete = budget.TotalValueToComplete.ToString(ApiConstants.DefaultStringDecimalFormat),
                    GrossProfitPercentage = budget.GrossProfitPercentage.ToPercentageString()
                });

                if (!budget.Budgets.IsNullOrEmpty())
                    projectBudgetReports.AddRange(GenerateBudgetLaborReportResponse(budget.Budgets.ToList()));
            }

            return projectBudgetReports;
        }

        private List<ReportProjectBudgetMaterialResponseDto> GenerateBudgetMaterialReportResponse(List<ProjectBudgetDto> projectBudget)
        {
            var projectBudgetReports = new List<ReportProjectBudgetMaterialResponseDto>();
            if (projectBudget.IsNullOrEmpty()) { return projectBudgetReports; }

            foreach (var budget in projectBudget)
            {
                projectBudgetReports.Add(new ReportProjectBudgetMaterialResponseDto()
                {
                    ProjectName = budget.Name,
                    CostCode = budget.Code,
                    BudgetCost = budget.TotalCost.ToCurrencyString(),
                    BudgetSell = budget.IsParent ? budget.TotalSell.ToCurrencyString()
                        : budget.Sell.ToCurrencyString(),
                    ActualCost = budget.TotalActual.ToCurrencyString(),
                    CommittedCost = budget.TotalCommitted.ToCurrencyString(),
                    ActualSell = budget.TotalSellToDate.ToCurrencyString(),
                    CostToComplete = budget.TotalValueToComplete.ToCurrencyString(),
                    GrossProfitPercentage = budget.GrossProfitPercentage.ToPercentageString(),
                });

                if (!budget.Budgets.IsNullOrEmpty())
                    projectBudgetReports.AddRange(GenerateBudgetMaterialReportResponse(budget.Budgets.ToList()));
            }

            return projectBudgetReports;
        }
    }
}
