using System.Threading.Tasks;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IReportGenerateDirector
    {
        bool HasFactory { get; }
        void SetReportGenerate(IReportGenerate reportGenerate);

        Task<ReportGenerateModel> GenerateViewTableAsync();
        Task<FileData> GenerateCsvDocumentAsync();
        Task<FileData> GenerateExcelDocumentAsync();
        Task<FileData> GeneratePdfDocumentAsync();
        Task<FileData> GeneratePdfDocumentPreviewAsync();
    }
}
