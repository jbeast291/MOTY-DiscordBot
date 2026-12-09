using Discord.Interactions;

namespace MOTY_DiscordBot.Discord;

public class TestCommand : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("test", "Test command")]
    public async Task TestAsync()
    {
        await RespondAsync($"Hello!", ephemeral: false);
    }
}