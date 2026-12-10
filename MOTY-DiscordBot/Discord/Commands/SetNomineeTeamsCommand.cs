using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class SetNomineeTeamsCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("set_nominee_teams", "Sets the teams of the given nominee.")]
    public async Task RunCommand(
        [Summary("user", "The nominee.")] IUser user,
        [Summary("mod", "The names of the teams, separated by commas.")] string teamNames)
    {
        string[] teams = teamNames.Split(',').Select(s => s.Trim()).ToArray();
        
        var existingNomineeData = await database.GetNomineeDataIfNominated(user.Id);
        bool userHasSetTeamsAlready = existingNomineeData?.Teams.Any() ?? false;

        if (await database.SetNomineeTeams(user.Id, teams))
        {
            string messageText = $"Set {teams.Length} team(s) for nominee {user.GlobalName}.";
            if (userHasSetTeamsAlready) messageText += " Overwrote all previously set teams.";
            messageText += " Specified team(s): " + string.Join(", ", teams) + ".";
            await RespondAsync(messageText, ephemeral: false);
        }
        else
        {
            await RespondAsync($"User {user.Username} is not nominated. Could not update team names.", ephemeral: false);
        }
    }
}