using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
{
    public class ReportGenerateModel
    {
        public IEnumerable<dynamic> DataRecords { get; private set; }
        public int TotalCount { get; private set; }

        public ReportGenerateModel()
        {
        }

        public void UpdateDataRecords<TResponse>(
            IEnumerable<TResponse> dataRecords,
            int totalCount)
        {
            DataRecords = (IEnumerable<dynamic>)dataRecords;
            TotalCount = totalCount;
        }
    }
}
