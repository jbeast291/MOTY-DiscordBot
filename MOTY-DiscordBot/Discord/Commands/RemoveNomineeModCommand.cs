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
        [Summary("mod_id", "The ID of the mod. Format: 'platform:game_name:nexus_id'. Example: 'nexus:subnautica:1820'")] string modId)
    {
        Nominee? nominee = await database.GetNomineeDataIfNominated(user.Id);
        
        if (nominee == null)
        {
            await RespondAsync($"User {user.Username} is not nominated.", ephemeral: true);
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