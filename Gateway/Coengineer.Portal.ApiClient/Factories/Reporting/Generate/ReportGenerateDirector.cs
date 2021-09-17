using System.Threading.Tasks;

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

            return _reportGenerate.GetReport();
        }

        public async Task GenerateExcelDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReport();
            if (generatedReport == null) { return; }

            // Add the excel document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }

        public async Task GeneratePdfDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReport();
            if (generatedReport == null) { return; }

            // Add the Pdf document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }

        public async Task GenerateCsvDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReport();
            if (generatedReport == null) { return; }

            // Add the Csv document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }
    }
}
