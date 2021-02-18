namespace Coengineer.Portal.Core
{
    public interface ICoreEventbusOptions
    {
        string RabbitMqHost { get; }

        string RabbitMqUser { get; }

        string RabbitMqPassword { get; }

        string RabbitMqRetryCount { get; }

        string RabbitMqQueueName { get; }

        string RabbitMqExchange { get; set; }
    }
}
