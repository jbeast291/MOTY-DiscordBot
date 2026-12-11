using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class AddNomineeCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("add_nominee", "Adds a nominee to the ballot.")]
    public async Task RunCommand([Summary("user", "The user to nominate.")] IUser user)
    {
        if (await database.AddNominee(user.Id))
            await RespondAsync($"Added user '{user.GlobalName}' to ballot.", ephemeral: false);
        else
            await RespondAsync($"Nominee '{user.Mention}' has already been added.", ephemeral: true);
    }
}