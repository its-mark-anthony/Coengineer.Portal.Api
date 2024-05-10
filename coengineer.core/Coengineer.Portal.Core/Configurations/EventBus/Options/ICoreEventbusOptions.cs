namespace Coengineer.Portal.Core
{
    public interface ICoreEventbusOptions
    {
        string RabbitMqHost { get; }

        string RabbitMqPort { get; }

        string RabbitMqUser { get; }

        string RabbitMqPassword { get; }

        string RabbitMqRetryCount { get; }

        string RabbitMqExchange { get; }

        string RabbitMqQueueName { get; }

        string RabbitMqWebstompHost { get; }

        string RabbitMqWebstompPort { get; }

        string RabbitMqWebstompUser { get; }

        string RabbitMqWebstompPassword { get; }

        string RabbitMqWebstompTopic { get; }

        string RabbitMqWebstompSalt { get; }

        string RabbitMqWebstompRoutePrefix { get; }
    }
}
