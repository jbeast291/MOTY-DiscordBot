using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Interfaces;

public interface IDatabaseAccess
{
    string DatabaseName { get; }
    Task<bool> AddNominee(ulong userId);
    Task<bool> RemoveNominee(ulong userId);
    Task<bool> SetNomineeMods(ulong nomineeId, Mod[] mods);
    Task<bool> AddOrReplaceNomineeMod(ulong nomineeId, Mod mod);
    Task<bool> RemoveNomineeMod(ulong nomineeId, Mod mod);
    Task<bool> SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams);
    Task<IReadOnlyCollection<Nominee>> ReadAllNominees();
    Task<Nominee?> GetNomineeDataIfNominated(ulong userId);
    Task<IReadOnlyCollection<Ballot>> ReadAllBallots();
    Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee);
    Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee);
    Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee);
    Task<Ballot?> GetBallot(ulong userId);
}