using MOTY_DiscordBot.Records;

namespace MOTY_DiscordBot.Interfaces;

public interface IVotingControls
{
    VoteResult CastFirstChoiceVote(ulong voter, ulong nominee);
    VoteResult CastSecondChoiceVote(ulong voter, ulong nominee);
    VoteResult CastThirdChoiceVote(ulong voter, ulong nominee);
    Ballot GetBallot(ulong userId);
}