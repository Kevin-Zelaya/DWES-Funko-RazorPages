
using Serilog;
using StackExchange.Redis;

public static class RedisConnectionConfig
{
    public static IServiceCollection AddRedisConnection(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        Log.Information("Configurando la conexión a Redis...");

        var redisConfig = configuration
            .GetSection("Redis")
            .Get<RedisConfig>()
            ?? throw new InvalidOperationException(
                "No se ha encontrado la configuración de Redis.");

        ConfigurationOptions options;

        if (redisConfig.ConnectionString.StartsWith(
            "redis://", StringComparison.OrdinalIgnoreCase) ||
            redisConfig.ConnectionString.StartsWith(
            "rediss://", StringComparison.OrdinalIgnoreCase))
        {
            var uri = new Uri(redisConfig.ConnectionString);
            var credentials = uri.UserInfo.Split(':', 2);

            options = new ConfigurationOptions
            {
                Ssl = uri.Scheme == "rediss",
                AbortOnConnectFail = false,
                AllowAdmin = true,
                User = credentials.Length > 0
                    ? Uri.UnescapeDataString(credentials[0])
                    : null,
                Password = credentials.Length > 1
                    ? Uri.UnescapeDataString(credentials[1])
                    : null
            };

            options.EndPoints.Add(uri.Host, uri.Port);
        }
        else
        {
            options = ConfigurationOptions.Parse(
                redisConfig.ConnectionString);
            options.AllowAdmin = true;
        }

        var redis = ConnectionMultiplexer.Connect(options);

        services.AddSingleton<IConnectionMultiplexer>(redis);

        Log.Information("Conexión a Redis configurada correctamente.");

        return services;
    }
}
