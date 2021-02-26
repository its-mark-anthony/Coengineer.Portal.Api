using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobConnectionDto
    {
        public string Host { get; set; }

        public string ExchangeKey { get; set; }

        public string DestinationQueue { get; set; }

        public string DestinationKey { get; set; }

        public string DestinationRoute { get; set; }

        public Instant Expiry { get; set; }
    }
}
