using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Interfaces;

public interface IDatabaseAccess
{
    string DatabaseName { get; }
    bool AddNominee(ulong userId);
    bool RemoveNominee(ulong userId);
    bool SetNomineeMods(ulong nomineeId, Mod[] mods);
    bool AddOrReplaceNomineeMod(ulong nomineeId, Mod mod);
    bool RemoveNomineeMod(ulong nomineeId, Mod mod);
    bool SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams);
    IReadOnlyCollection<Nominee> ReadAllNominees();
    Nominee? GetNomineeDataIfNominated(ulong userId);
    IReadOnlyCollection<Ballot> ReadAllBallots();
    Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee);
    Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee);
    Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee);
    Task<Ballot?> GetBallot(ulong userId);
}