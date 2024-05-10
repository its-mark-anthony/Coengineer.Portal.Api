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

        public string RabbitMqPort { get; set; }

        public string RabbitMqWebstompHost { get; set; }

        public string RabbitMqWebstompPort { get; set; }

        public string RabbitMqWebstompUser { get; set; }

        public string RabbitMqWebstompPassword { get; set; }

        public string RabbitMqWebstompTopic { get; set; }

        public string RabbitMqWebstompSalt { get; set; }

        public string RabbitMqWebstompRoutePrefix { get; set; }
    }
}
