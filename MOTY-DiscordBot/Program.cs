using System.Text;
using dotenv.net;
using dotenv.net.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MOTY_DiscordBot.Database;
using MOTY_DiscordBot.Discord;
using MOTY_DiscordBot.Interfaces;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        //var testDatabase = new TestDatabase();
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
                .Configure<DiscordConfig>(context.Configuration.GetSection(nameof(DiscordConfig)))
                .Configure<DatabaseConfig>(context.Configuration.GetSection(nameof(DatabaseConfig)))
                .AddSingleton<DatabaseConnector>()
                .AddSingleton<IDatabaseAccess>(sp => sp.GetRequiredService<DatabaseConnector>())
                .AddHostedService(sp => sp.GetRequiredService<DatabaseConnector>())
                .AddHostedService<DiscordBotService>();
            })
            .Build();

        await host.RunAsync();
    }
}

public sealed class DiscordConfig
{
    public required string Token { get; init; }
    public required ulong GuildId { get; init; }
}

public sealed class DatabaseConfig
{
    public required string Host { get; init; }
    public required string Port { get; init; }
    public required string Database { get; init; }
    public required string User { get; init; }
    public required string Password { get; init; }
}