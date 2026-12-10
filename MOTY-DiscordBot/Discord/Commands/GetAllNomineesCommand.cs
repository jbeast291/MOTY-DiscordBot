using System.Text;
using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class GetAllNomineesCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("get_all_nominees", "Get a text file of the current nominees.")]
    public async Task RunCommand(
        [Summary("with_mods", "export with each mod a user has")] bool withMods = true,
        [Summary("with_teams", "export with each team a user is in")] bool withTeams = true
    ) {
        await DeferAsync();
        IReadOnlyCollection<Nominee> scores = await database.ReadAllNominees();

        var sb = new StringBuilder();
        foreach (Nominee nominee in scores)
        {
            IUser user = await Context.Client.GetUserAsync(nominee.UserId);
            sb.AppendLine($"{user.Username} ({nominee.UserId}):");
            if (nominee.Nickname != null) {
                sb.AppendLine($"\tnicknameOverride: {nominee.Nickname}");
            }

            if (withMods) {
                sb.AppendLine($"\tMods:");
                foreach ((string modID, ModData modData) in nominee.Mods) {
                    sb.AppendLine($"\t\t{modData.Name}");
                    sb.AppendLine($"\t\t\tID: {modID}");
                    sb.AppendLine($"\t\t\tTeamProject: {modData.TeamProject}");
                    sb.AppendLine($"\t\t\tURL: {modData.Url}");
                }
            }

            if (withTeams) {
                sb.AppendLine($"\tTeams:");
                foreach (string team in nominee.Teams) {
                    sb.AppendLine($"\t\t{team}");
                }
            }
        }

        byte[] byteArray = Encoding.UTF8.GetBytes(sb.ToString());
        using var stream = new MemoryStream(byteArray);
        await FollowupWithFileAsync(
            fileStream: stream,
            fileName: "all_nominees.txt",
            text: "All nominees:"
        );
    }
}