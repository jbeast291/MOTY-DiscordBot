using MOTY_DiscordBot.Data;

namespace MOTY_DiscordBot.Interfaces;

public interface IDatabaseAccess
{
    string DatabaseName { get; }
    Task<bool> IsNominee(ulong userId);
    Task<bool> AddNominee(ulong userId);
    Task<bool> RemoveNominee(ulong userId);
    Task<bool> ClearModsFromNominee(ulong nomineeId);
    Task<bool> AddModToNominee(ulong nomineeId, string modId);
    Task<bool> RemoveModFromNominee(ulong nomineeId, string modId);
    Task<bool> SetNomineeTeams(ulong nomineeId, IReadOnlyCollection<string> teams);
    Task AddOrSetModData(string modId, ModData data);
    Task<IReadOnlyCollection<Nominee>> ReadAllNominees();
    Task<IReadOnlyCollection<Ballot>> ReadAllBallots();
    Task<IReadOnlyCollection<NomineeScores>> GetAllNomineeScores();
    Task<VoteResult> CastFirstChoiceVote(ulong voter, ulong nominee);
    Task<VoteResult> CastSecondChoiceVote(ulong voter, ulong nominee);
    Task<VoteResult> CastThirdChoiceVote(ulong voter, ulong nominee);
    Task<Ballot?> GetBallot(ulong userId);
}