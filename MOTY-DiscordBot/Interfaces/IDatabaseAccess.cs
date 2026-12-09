using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Interfaces;

public interface IDatabaseAccess
{
    string DatabaseName { get; }
    bool AddNominee(ulong userId);
    bool RemoveNominee(ulong userId);
    bool SetNomineeMods(ulong userId, string[] mods);
    bool SetNomineeTeams(ulong userId, string[] teams);
    IReadOnlyCollection<Nominee> ReadAllNominees();
    Nominee? FetchNomineeData(ulong userId);
    IReadOnlyCollection<Ballot> ReadAllBallots();
    VoteResult CastFirstChoiceVote(ulong voter, ulong nominee);
    VoteResult CastSecondChoiceVote(ulong voter, ulong nominee);
    VoteResult CastThirdChoiceVote(ulong voter, ulong nominee);
    Ballot? GetBallot(ulong userId);
}