using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Coengineer.Portal.Caching.Redis
{
    public class RedisCacheOperation : ICacheOperation
    {
        private readonly ILogger<RedisCacheOperation> _logger;
        private readonly ICacheConfig _config;
        private static ConnectionMultiplexer? _redisClient;

        public RedisCacheOperation(
            ICacheConfig config,
            ILogger<RedisCacheOperation> logger)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<TData?> GetAsync<TData>(string key)
            where TData : class
        {
            var cmd = await GetDatabaseAsync();
            if (cmd == null || key == null)
            {
                return null;
            }

            try
            {
                var response = await cmd.StringGetAsync(key);
                return response.HasValue ?
                    (response.ToString()).DeserializeEntity<TData>() :
                    null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unable to get the data: {ex.Message}");
                return null;
            }
        }

        public async Task StoreAsync<TData>(string key, TData value, int? hours = null)
        {
            var cmd = await GetDatabaseAsync();
            if (cmd == null)
            {
                _logger.LogError($"Unable to store the data because redis connection is null.");
                return;
            }

            TimeSpan timeSpan = hours.HasValue ?
                TimeSpan.FromHours(GetExpirationInHours(hours.Value)) :
                TimeSpan.FromHours(GetMaxExipirationInHours());

            await cmd.StringSetAsync(
                key,
                value.SerializeEntity(),
                timeSpan,
                When.Always,
                CommandFlags.FireAndForget);
        }

        public async Task StoreAsync(string key, object obj, int? hours = null)
        {
            var cmd = await GetDatabaseAsync();
            if (cmd == null)
            {
                _logger.LogError($"Unable to store the data because redis connection is null.");
                return;
            }

            TimeSpan timeSpan = hours.HasValue ?
                TimeSpan.FromHours(GetExpirationInHours(hours.Value)) :
                TimeSpan.FromHours(GetMaxExipirationInHours());

            await cmd.StringSetAsync(
                key,
                obj.SerializeEntity(),
                timeSpan,
                When.Always,
                CommandFlags.FireAndForget);
        }

        public async Task RemoveAsync(string key)
        {
            var cmd = await GetDatabaseAsync();
            if (cmd == null)
            {
                _logger.LogError($"Unable to clear the data because redis connection is null.");
                return;
            }

            await cmd.KeyDeleteAsync(key);
        }

        private async Task<IDatabase?> GetDatabaseAsync()
        {
            var connection = await GetConnectionAsync();

            if (connection != null)
            {
                return connection.GetDatabase();
            }
            return null;
        }

        private async Task<ConnectionMultiplexer?> GetConnectionAsync()
        {
            try
            {
                _redisClient = _redisClient ?? await ConnectionMultiplexer.ConnectAsync(GetConnectionString());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unable to establish connection to redis: ${ex.Message}");
                _redisClient = null;
            }

            return _redisClient;
        }

        private string GetConnectionString()
        {
            // Check localhost or docker default ip.
            if (_config.Host.Equals("localhost") || _config.Host.Equals("172.17.0.1"))
            {
                return $"{_config.Host}:{_config.Port},allowAdmin=true";
            }

            return $"{_config.Host}:{_config.Port}," +
                $"password={_config.Password}," +
                $"allowAdmin=true";
        }

        private double GetExpirationInHours(int hours = 0)
        {
            if (hours > 0)
            {
                return hours;
            }

            return _config.MaxStoreTimeInHour;
        }

        private double GetMaxExipirationInHours()
        {
            return _config.MaxStoreTimeInHour > 0 ? _config.MaxStoreTimeInHour : 24;
        }
    }
}
