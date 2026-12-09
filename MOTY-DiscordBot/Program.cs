using System.Text;
using dotenv.net;
using dotenv.net.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MOTY_DiscordBot.Discord;
using MOTY_DiscordBot.Interfaces;
using MOTY_DiscordBot.Testing;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        var testDatabase = new TestDatabase();
        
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
                .AddSingleton<IAdminDatabaseAccess>(testDatabase)
                .AddSingleton<IVotingControls>(testDatabase)
                .Configure<DiscordConfig>(context.Configuration.GetSection(nameof(DiscordConfig)))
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