using System.Reflection;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MOTY_DiscordBot.Discord;

public class DiscordBotService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly DiscordConfig _config;
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactions;

    public DiscordBotService(IOptions<DiscordConfig> options, IServiceProvider services)
    {
        _services = services;
        _config = options.Value;

        _client = new DiscordSocketClient(new DiscordSocketConfig {
            GatewayIntents = GatewayIntents.Guilds
        });
        _client.Log += LogAsync;
        _client.Ready += OnReadyAsync;

        _interactions = new InteractionService(_client.Rest);
        _interactions.Log += LogAsync;

        _client.InteractionCreated += OnInteractionCreatedAsync;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(_config.Token))
            throw new InvalidOperationException("Discord bot token is missing.");

        await _client.LoginAsync(TokenType.Bot, _config.Token);
        await _client.StartAsync();

        try {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        } catch (TaskCanceledException) { }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _client.StopAsync();
        await _client.LogoutAsync();
        await base.StopAsync(cancellationToken);
    }

    private async Task OnReadyAsync()
    {
        using var scope = _services.CreateScope();

        await _interactions.AddModulesAsync(
            Assembly.GetExecutingAssembly(),
            scope.ServiceProvider
        );

        if (_config.GuildId != 0)
        {
            await _interactions.RegisterCommandsToGuildAsync(_config.GuildId, true);
            Console.WriteLine($"Discord slash commands registered to guild {_config.GuildId}");
        }
        else
        {
            await _interactions.RegisterCommandsGloballyAsync(true);
            Console.WriteLine("Discord slash commands registered globally");
        }
    }

    private async Task OnInteractionCreatedAsync(SocketInteraction interaction)
    {
        try {
            var context = new SocketInteractionContext(_client, interaction);
            var result = await _interactions.ExecuteCommandAsync(context, _services);

            if (!result.IsSuccess && interaction.Type == InteractionType.ApplicationCommand)
            {
                if (!interaction.HasResponded)
                {
                    await interaction.RespondAsync(
                        $"Command failed: {result.ErrorReason}",
                        ephemeral: true);
                }
            }
        } catch (Exception ex) {
            Console.WriteLine($"Discord interaction error: {ex}");

            if (!interaction.HasResponded)
            {
                await interaction.RespondAsync(
                    "An unexpected error occurred.",
                    ephemeral: true);
            }
        }
    }

    private static Task LogAsync(LogMessage msg)
    {
        Console.WriteLine($"[Discord] {msg}");
        return Task.CompletedTask;
    }
}