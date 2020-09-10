using System;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ReportContextBase
    {
        public abstract Task<GenerateReportResponseDto> GenerateAsync(
            dynamic payload,
            ReportDetailsDto report,
            Paging paging);

        public abstract Task<DataTable> GenerateTableAsync(
            dynamic payload,
            ReportDetailsDto report);

        protected TEntity ConvertToEntity<TEntity>(dynamic dynamicData)
            where TEntity : new()
        {
            if (Object.ReferenceEquals(null, dynamicData)) return new TEntity();

            var options = SerializerUtility.GetJsonSerializerOptions();
            string dynamicJson = JsonSerializer.Serialize(dynamicData, options);

            return dynamicJson.DeserializeEntity<TEntity>();
        }
    }
}
