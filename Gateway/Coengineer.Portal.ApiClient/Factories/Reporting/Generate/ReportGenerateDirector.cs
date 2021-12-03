using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.ApiClient
{
    public class ReportGenerateDirector
    {
        private readonly IReportGenerate _reportGenerate;

        public ReportGenerateDirector(IReportGenerate reportGenerate)
        {
            _reportGenerate = reportGenerate;
        }

        public async Task<ReportGenerateModel> GenerateViewTable()
        {
            await _reportGenerate.BuildContentAsync();

            return _reportGenerate.GetReportGenerateModel();
        }

        public async Task<byte[]> GenerateExcelDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportGenerateModel();
            if (generatedReport == null) { return null; }
            return null;

            // Add the excel document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }

        public async Task<byte[]> GeneratePdfDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportGenerateModel();
            if (generatedReport == null) { return null; }
            return null;

            // Add the Pdf document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }

        public async Task<byte[]> GenerateCsvDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportDataTable();
            return ExportUtility.ExportCsv(generatedReport);
        }
    }
}
