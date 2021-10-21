using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ContractRetentionType
    {
        No = 0,
        BankGuarantee = 1,
        Retention = 2
    }
}
