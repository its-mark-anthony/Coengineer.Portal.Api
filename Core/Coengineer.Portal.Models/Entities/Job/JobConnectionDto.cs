using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobConnectionDto
    {
        public string Host { get; set; }

        public string ExchangeKey { get; set; }

        public string RoutingKey { get; set; }

        public string RoutingHeaders { get; set; }

        public Instant Expiry { get; set; }
    }
}
