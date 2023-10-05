using Coengineer.Portal.Shared;
using System.Threading.Tasks;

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
    }
}
