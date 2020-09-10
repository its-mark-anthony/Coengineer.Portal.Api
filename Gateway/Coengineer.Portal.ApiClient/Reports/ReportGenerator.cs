using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ReportGenerator
    {
        private readonly Dictionary<ModuleCode, ReportContextBase> _contexts;

        public ReportGenerator()
        {
            _contexts = new Dictionary<ModuleCode, ReportContextBase>();
        }

        public void Add(KeyValuePair<ModuleCode, ReportContextBase> keyValuePair)
        {
            _contexts.Add(keyValuePair.Key, keyValuePair.Value);
        }

        public void AddRange(IEnumerable<KeyValuePair<ModuleCode, ReportContextBase>> keyValuePairs)
        {
            var xx = new List<string>();
            xx.AddRange(new[] { "", "" });
            keyValuePairs.ToList().ForEach(keyValuePair => Add(keyValuePair));
        }

        public async Task<GenerateReportResponseDto> GenerateAsync(
            ModuleCode code,
            dynamic payload,
            ReportDetailsDto report,
            Paging paging)
        {
            var isObtained = _contexts.TryGetValue(code, out var reportGenerator);
            if (!isObtained) throw new KeyNotFoundException();

            return await reportGenerator.GenerateAsync(payload, report, paging);
        }

        public async Task<DataTable> GenerateTableAsync(
            ModuleCode code,
            dynamic payload,
            ReportDetailsDto report)
        {
            var isObtained = _contexts.TryGetValue(code, out var reportGenerator);
            if (!isObtained) throw new KeyNotFoundException();

            return await reportGenerator.GenerateTableAsync(payload, report);
        }
    }
}
