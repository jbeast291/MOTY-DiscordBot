using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class UpdateModDataCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("update_mod_data", "Update's a given mod's data.")]
    public async Task RunCommand(
        [Summary("mod_name", "The name of the mod.")] string modName,
        [Summary("mod_url", "The link to the mod.")] string modLink,
        [Summary("is_team_project", "If true, the mod is listed as a team project.")] bool isTeamProject = false
        )
    {
        if (!ModUtils.TryParseNexusModId(modLink, out var modId))
        {
            await RespondAsync("This link looks invalid. Could not parse the mod ID.");
            return;
        }

        await database.AddOrSetModData(modId, new ModData(modName, modLink, isTeamProject));
        await RespondAsync($"Updated data for mod '{modName}'.", ephemeral: true);
    }
}