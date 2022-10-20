using GrowthBook;
using System.Net;

namespace Coengineer.Portal.FeatureManagement.GrowthBook
{
    public class GrowthBookFeatureResponse
    {
        public HttpStatusCode Status { get; set; }
        public IDictionary<string, Feature>? Features { get; set; }
        public DateTimeOffset? DateUpdated { get; set; }
    }
}
