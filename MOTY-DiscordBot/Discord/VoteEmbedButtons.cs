using Discord;
using Discord.Interactions;
using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Discord;

public partial class VoteEmbed
{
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