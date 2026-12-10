using System.Text;
using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord.Commands;

public class ViewCurrentResultsCommand(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("current_scores", "Get a text file of the current scores")]
    public async Task RunCommand() {
        await DeferAsync();
        IReadOnlyCollection<NomineeScores> scores = await database.GetAllNomineeScores();

        var sb = new StringBuilder();
        sb.AppendLine("ID,Username,TotalScore,FirstVotes,SecondVotes,ThirdVotes");
        foreach (NomineeScores nomineeScore in scores)
        {
            IUser user = await Context.Client.GetUserAsync(nomineeScore.UserId);
            sb.AppendLine($"{nomineeScore.UserId}," +
                          $"{user.Username}," +
                          $"{nomineeScore.totalScore}," +
                          $"{nomineeScore.firstVotes}," +
                          $"{nomineeScore.secondVotes}," +
                          $"{nomineeScore.thirdVotes}");
        }

        byte[] byteArray = Encoding.UTF8.GetBytes(sb.ToString());
        using var stream = new MemoryStream(byteArray);
        await FollowupWithFileAsync(
            fileStream: stream,
            fileName: "current_scores.csv",
            text: "Current scoring:"
        );
    }
}