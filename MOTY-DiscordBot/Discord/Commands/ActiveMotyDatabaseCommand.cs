using Discord.Interactions;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class ActiveMotyDatabaseCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("check_active_moty_database", "Checks the active MOTY database.")]
    public async Task RunCommand()
    {
        await RespondAsync(BuildResponse(), ephemeral: false);
    }

    private string BuildResponse()
    {
        var nominees = database.ReadAllNominees();
        var ballots = database.ReadAllBallots();
        return $"""
                **Current database name**: {database.DatabaseName}
                **Registered nominees**: {nominees.Count}
                **Number of submitted ballots**: {ballots.Count}
                """;
    }
}