namespace Coengineer.Portal.Core
{
    public class CoreEventbusOptions : ICoreEventbusOptions
    {
        public string RabbitMqHost { get; set; }

        public string RabbitMqUser { get; set; }

        public string RabbitMqPassword { get; set; }

        public string RabbitMqRetryCount { get; set; }

        public string RabbitMqQueueName { get; set; }

        public string RabbitMqExchange { get; set; }
    }
}
