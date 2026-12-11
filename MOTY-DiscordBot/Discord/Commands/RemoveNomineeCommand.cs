using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class RemoveNomineeCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("remove_nominee", "Removes a nominee from the ballot.")]
    public async Task RunCommand(
        [Summary("user", "The nominee.")] IUser user,
        [Summary("are_you_sure", "Are you sure?")] bool areYouSure
    ) {
        if (!areYouSure) 
        {
            await RespondAsync("Canceling action.");
        }
        else
        {
            await database.RemoveNominee(user.Id);
            await RespondAsync($"Nominee {user.GlobalName} has been removed.", ephemeral: false);
        }
    }
}