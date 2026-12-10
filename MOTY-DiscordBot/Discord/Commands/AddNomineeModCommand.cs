using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class AddNomineeModCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("add_nominee_mod", "Adds a mod to a nominee's contributions.")]
    public async Task RunCommand(
        [Summary("user", "The nominee.")] IUser user,
        [Summary("mod_name", "The name of the mod.")] string modName,
        [Summary("mod_url", "The link to the mod.")] string modLink,
        [Summary("is_team_project", "If true, the mod is listed as a team project.")] bool isTeamProject = false
        )
    {
        if (!ModUtils.TryParseNexusModId(modLink, out var modId))
        {
            await RespondAsync("This link looks invalid. Could not parse mod ID.");
            return;
        }
        
        Nominee? nominee = await database.GetNomineeDataIfNominated(user.Id);
        
        if (nominee == null)
        {
            await RespondAsync($"User {user.Username} is not nominated.", ephemeral: true);
            return;
        }
        
        if (await database.AddOrReplaceNomineeMod(user.Id, modId, new ModData(modName, modLink, isTeamProject)))
        {
            await RespondAsync($"Added mod {modName} to nominee {user.Username}.", ephemeral: true);
        }
        else
        {
            await RespondAsync($"Couldn't add {modName} to nominee {user.Username}.", ephemeral: true);
        }
    }
}