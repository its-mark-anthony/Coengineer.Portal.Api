using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.ApiClient
{
    public class ReportGenerateModel
    {
        public IEnumerable<dynamic> DataRecords { get; private set; }
        public int TotalCount => DataRecords?.Count() ?? 0;

        public ReportGenerateModel()
        {
        }

        public void UpdateDataRecords<TResponse>(IEnumerable<TResponse> dataRecords)
        {
            DataRecords = (IEnumerable<dynamic>)dataRecords;
        }
    }
}
