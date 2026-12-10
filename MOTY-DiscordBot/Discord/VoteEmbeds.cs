using System.Text;
using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;
using MOTY_DiscordBot.Discord.Commands;
using MOTY_DiscordBot.Interfaces;

namespace MOTY_DiscordBot.Discord;

public class VoteEmbeds(IDatabaseAccess database) : InteractionModuleBase<SocketInteractionContext>
{
    private const string NoSelectionString = "Nobody yet";
    private const string UnknownUserString = "unknown user";

    [DefaultMemberPermissions(CommandConfiguration.GlobalCommandPermission)]
    [SlashCommand("generate_moty_embeds", "Creates all embeds in the current channel.")]
    public async Task RunCommand()
    {
        await DeferAsync(ephemeral: true);

        string text = "Completed.";
        try
        {
            foreach (var nominee in await database.ReadAllNominees())
            {
                var nomineeUser = await Context.Client.GetUserAsync(nominee.UserId);

                string name = string.IsNullOrEmpty(nominee.Nickname) ? nomineeUser.GlobalName : nominee.Nickname;
                string desc = await GetEmbedDescriptionText(nominee, nomineeUser);

                // TODO: Add mod names, team names, profile picture, and more to embed
                var embed = new EmbedBuilder()
                    .WithTitle($"Vote For {name}")
                    .WithDescription(desc)
                    .WithColor(Color.Teal)
                    .WithThumbnailUrl(nomineeUser.GetAvatarUrl())
                    .Build();

                var components = new ComponentBuilder()
                    .WithButton("Vote for 1st 🥇", style: ButtonStyle.Success, customId: $"vote1st:{nominee.UserId}")
                    .WithButton("Vote for 2nd 🥈", style: ButtonStyle.Primary, customId: $"vote2nd:{nominee.UserId}")
                    .WithButton("Vote for 3rd 🥉", style: ButtonStyle.Secondary, customId: $"vote3rd:{nominee.UserId}")
                    .Build();

                await Context.Channel.SendMessageAsync(
                    embed: embed,
                    components: components
                );
            }

            text = "Generated embeds";
        }
        catch (Exception e)
        {
            text = "Exception thrown: " + e.Message;
            Console.WriteLine(e);
        }
        finally
        {
            await ModifyOriginalResponseAsync(msg => { msg.Content = text; });
        }
    }

    private async Task<string> GetEmbedDescriptionText(Nominee nominee, IUser nomineeUser)
    {
        StringBuilder sb = new StringBuilder();

        // first line @Kallie23 (thekallie23)
        sb.Append(nomineeUser.Mention);
        sb.Append(" (");
        sb.Append(nomineeUser.Username);
        sb.AppendLine(")");
        sb.AppendLine();

        var modsArray = nominee.Mods.Values.ToArray();
        var teamsArray = nominee.Teams.ToArray();

        if (modsArray.IsNullOrEmpty() && teamsArray.IsNullOrEmpty())
        {
            sb.AppendLine("**No listed contributions**");
            sb.AppendLine();
        }
        else
        {
            if (!modsArray.IsNullOrEmpty())
            {
                sb.AppendLine("**Active Nexus mods from 2026:**");
                foreach (var mod in modsArray)
                {
                    sb.Append("- ");
                    bool isLink = Uri.IsWellFormedUriString(mod.Url, UriKind.RelativeOrAbsolute);
                    if (isLink)
                    {
                        sb.Append('[');
                        sb.Append(mod.Name);
                        sb.Append(']');
                        sb.Append('(');
                        sb.Append(mod.Url);
                        sb.Append(')');
                    }
                    else
                    {
                        sb.Append(mod.Name);
                    }

                    if (mod.TeamProject)
                    {
                        sb.Append(" (team project)");
                    }

                    sb.AppendLine();
                }

                sb.AppendLine();
            }

            if (!teamsArray.IsNullOrEmpty())
            {
                sb.AppendLine("**Team Membership:**");
                foreach (var team in teamsArray)
                {
                    sb.Append("- ");
                    sb.AppendLine(team);
                }
                sb.AppendLine();
            }
        }

        // Nexus mod pages
        sb.AppendLine();

        return sb.ToString();
    }

    [ComponentInteraction("vote1st:*")]
    public async Task Vote1stAsync(string userId)
    {
        ulong nomineeId = ulong.Parse(userId);
        ulong voterId = Context.User.Id;

        var nominee = await Context.Client.GetUserAsync(nomineeId);

        VoteResult result = await database.CastFirstChoiceVote(voterId, nomineeId);
        string responseText = await GetVoteResponseText(voterId, nominee, "first", result);
        await RespondAsync(responseText, ephemeral: true);
    }

    [ComponentInteraction("vote2nd:*")]
    public async Task Vote2ndAsync(string userId)
    {
        ulong nomineeId = ulong.Parse(userId);
        ulong voterId = Context.User.Id;

        var nominee = await Context.Client.GetUserAsync(nomineeId);

        VoteResult result = await database.CastSecondChoiceVote(voterId, nomineeId);
        string responseText = await GetVoteResponseText(voterId, nominee, "second", result);
        await RespondAsync(responseText, ephemeral: true);
    }

    [ComponentInteraction("vote3rd:*")]
    public async Task Vote3rdAsync(string userId)
    {
        ulong nomineeId = ulong.Parse(userId);
        ulong voterId = Context.User.Id;

        var nominee = await Context.Client.GetUserAsync(nomineeId);

        VoteResult result = await database.CastThirdChoiceVote(voterId, nomineeId);
        string responseText = await GetVoteResponseText(voterId, nominee, "third", result);
        await RespondAsync(responseText, ephemeral: true);
    }

    private async Task<string> GetVoteResponseText(ulong voterId, IUser nominee, string place, VoteResult result)
    {
        string text = string.Empty;

        switch (result)
        {
            case VoteResult.VotingPeriodOver:
                return "The voting period has ended.";
            case VoteResult.NotNominated:
                return $"This user ({nominee.Mention}) is not nominated.";
            case VoteResult.VotedSuccessfully:
                text = $"Selected {nominee.Mention} as your {place} place vote.";
                break;
            case VoteResult.ChangedVote:
                text = $"Replaced your previous {place} vote. Your {place} vote is now {nominee.Mention}.";
                break;
            default:
                return "An unknown error occured";
        }

        var ballot = await database.GetBallot(voterId);
        if (ballot == null) return text;
        bool hasFirstChoice = ballot.FirstChoice != 0;
        bool hasSecondChoice = ballot.SecondChoice != 0;
        bool hasThirdChoice = ballot.ThirdChoice != 0;

        IUser? firstChoiceNominee = null;
        IUser? secondChoiceNominee = null;
        IUser? thirdChoiceNominee = null;

        if (hasFirstChoice)
        {
            firstChoiceNominee = await Context.Client.GetUserAsync(ballot.FirstChoice);
            if (firstChoiceNominee == null)
            {
                hasFirstChoice = false;
            }
        }

        if (hasSecondChoice)
        {
            secondChoiceNominee = await Context.Client.GetUserAsync(ballot.SecondChoice);
            if (secondChoiceNominee == null)
            {
                hasSecondChoice = false;
            }
        }

        if (hasThirdChoice)
        {
            thirdChoiceNominee = await Context.Client.GetUserAsync(ballot.ThirdChoice);
            if (thirdChoiceNominee == null)
            {
                hasThirdChoice = false;
            }
        }

        text += "\n\n## Your Current Selections\n";

        //1st
        text += "**1st choice** 🥇 (3 points): ";
        if (hasFirstChoice)
            text += firstChoiceNominee == null ? UnknownUserString : firstChoiceNominee.Mention;
        else
            text += NoSelectionString;
        text += '\n';
        
        // 2nd
        text += "**2nd choice** 🥈 (2 points): ";
        if (hasSecondChoice)
            text += secondChoiceNominee == null ? UnknownUserString : secondChoiceNominee.Mention;
        else
            text += NoSelectionString;
        
        // 3rd
        text += '\n';
        text += "**3rd choice** 🥉 (1 point): ";
        if (hasThirdChoice)
            text += thirdChoiceNominee == null ? UnknownUserString : thirdChoiceNominee.Mention;
        else
            text += NoSelectionString;
        
        return text;
    }
}