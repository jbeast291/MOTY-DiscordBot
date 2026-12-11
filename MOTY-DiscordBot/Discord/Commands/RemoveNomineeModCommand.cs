using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class RemoveNomineeModCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [RequireRole(1580807859032031313)]
    [SlashCommand("remove_nominee_mod", "Removes a mod from a nominee's contributions.")]
    public async Task RunCommand(
        [Summary("user", "The nominee.")] IUser user,
        [Summary("mod_url", "url of the mod")] string modLink
    ) {
        if (!(await database.IsNominee(user.Id)))
        {
            await RespondAsync($"User {user.Username} is not nominated.", ephemeral: true);
            return;
        }

        if (!IDParser.TryParseModId(modLink, out var modId))
        {
            await RespondAsync("This link looks invalid. Could not parse the mod ID.");
            return;
        }

        if (await database.RemoveModFromNominee(user.Id, modId))
        {
            await RespondAsync($"Removed mod from nominee {user.Username}.", ephemeral: true);
        }
        else
        {
            await RespondAsync($"Couldn't remove mod from nominee {user.Username}.", ephemeral: true);
        }
    }
}