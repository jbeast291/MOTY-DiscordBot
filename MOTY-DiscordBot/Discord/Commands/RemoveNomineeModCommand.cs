using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class RemoveNomineeModCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("remove_nominee_mod", "Removes a mod from a nominee's contributions.")]
    public async Task RunCommand(
        [Summary("user", "The nominee.")] IUser user,
        [Summary("mod_name", "The name of the mod to remove.")] string? modName = null,
        [Summary("mod_url", "The link to the mod to remove.")] string? modLink = null)
    {
        if (string.IsNullOrEmpty(modName) && string.IsNullOrEmpty(modLink))
        {
            await RespondAsync("Invalid arguments. You must specify at least a mod name or mod link.");
            return;
        }
        
        Nominee? nominee = await database.GetNomineeDataIfNominated(user.Id);
        
        if (nominee == null)
        {
            await RespondAsync($"User {user.Username} is not nominated.", ephemeral: true);
            return;
        }

        if (await database.RemoveNomineeMod(user.Id, new Mod(modName ?? string.Empty, modLink ?? string.Empty)))
        {
            await RespondAsync($"Removed mod from nominee {user.Username}.", ephemeral: true);
        }
        else
        {
            await RespondAsync($"Couldn't remove mod from nominee {user.Username}.", ephemeral: true);
        }
    }
}