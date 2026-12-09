using System.Text;
using dotenv.net;
using dotenv.net.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        using IHost host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration(config => {
                DotEnv.Load();
                config.AddDotNetEnv(options => { options
                    .WithProbeForEnv()
                    .WithEncoding(Encoding.UTF8)
                    .WithTrimValues()
                    .WithExceptions();
                });
            })
            .ConfigureServices((context, services) => { services
                .Configure<EnvConfig>(context.Configuration.GetSection(nameof(EnvConfig)))
                .AddHostedService<test>();
            })
            .Build();

        await host.RunAsync();
    }
}

public sealed class EnvConfig
{
    public required string myvar { get; init; }
}

internal sealed class test(IOptions<EnvConfig> config) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine($"Test value: {config.Value.myvar}");
            await Task.Delay(1000, stoppingToken);
        }
    }
}