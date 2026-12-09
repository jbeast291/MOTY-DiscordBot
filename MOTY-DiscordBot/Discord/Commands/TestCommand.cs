using Discord.Interactions;
using MOTY_DiscordBot.Discord.Commands;

namespace MOTY_DiscordBot.Discord;

public class TestCommand : InteractionModuleBase<SocketInteractionContext>
{
    [RequireUserPermission(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("test", "Test command")]
    public async Task RunCommand()
    {
        await RespondAsync($"Hello!", ephemeral: false);
    }
}