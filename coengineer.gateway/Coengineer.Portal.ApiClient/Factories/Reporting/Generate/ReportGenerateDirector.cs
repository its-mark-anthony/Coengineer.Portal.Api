using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ReportGenerateDirector : IReportGenerateDirector
    {
        private IReportGenerate _reportGenerate;

        public ReportGenerateDirector()
        {
        }

        public bool HasFactory => _reportGenerate != null;

        public void SetReportGenerate(IReportGenerate reportGenerate)
        {
            _reportGenerate = reportGenerate;
        }

        public async Task<ReportGenerateModel> GenerateViewTableAsync()
        {
            await _reportGenerate.BuildContentAsync();

            return _reportGenerate.GetReportGenerateModel();
        }

        public async Task<FileData> GenerateCsvDocumentAsync()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportDataTable();
            var reportBytes = ExportUtility.ExportCsv(generatedReport);

            return new FileData()
            {
                Content = reportBytes,
                FileName = $"{GenerateFileName()}.csv"
            };
        }

        public async Task<FileData> GenerateExcelDocumentAsync()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportDataTable();
            var reportBytes = ExportUtility.ExportExcel(generatedReport);
            if (generatedReport == null) { return null; }

            return new FileData()
            {
                Content = reportBytes,
                FileName = $"{GenerateFileName()}.xlsx"
            };
        }

        public async Task<FileData> GeneratePdfDocumentAsync()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var reportBytes = default(byte[]);
            var generatedReportHtml = await _reportGenerate.GetReportGenerateHtml();
            if (string.IsNullOrWhiteSpace(generatedReportHtml)) 
            {
                var generatedReport = _reportGenerate.GetReportDataTable();
                reportBytes = ExportUtility.ExportPdf(generatedReport);
                if (generatedReport == null) { return null; }
            }
            else
                reportBytes = ExportUtility.ExportPdf(generatedReportHtml);

            return new FileData()
            {
                Content = reportBytes,
                FileName = $"{GenerateFileName()}.pdf"
            };
        }

        public async Task<FileData> GeneratePdfDocumentPreviewAsync()
        {
            await _reportGenerate.BuildHeaderAsync();

            var generatedReportHtml = await _reportGenerate.GetReportGenerateHtml(true);
            if (string.IsNullOrWhiteSpace(generatedReportHtml))
            {
                return null;
            }
            else
            {
                var reportBytes = ExportUtility.ExportPdf(generatedReportHtml);
                return new FileData()
                {
                    Content = reportBytes,
                    FileName = $"{GenerateFileName()}.pdf"
                };
            }
        }

        private string GenerateFileName()
        {
            return @$"{ _reportGenerate
                .GetReportDetails()
                .Name
                .ToPascalCase()
                .ToSnakeCase() }-{ NodatimeUtility.GetTimestamp() }";
        }
    }
}
